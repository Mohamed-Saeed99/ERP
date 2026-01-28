import { Component, EventEmitter, Output } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { Customers } from '../../../core/models/system-settings/customers';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { CrmService } from '../../../core/services/crm.service';
import { ProjectsService } from '../../../core/services/projects.service';
import { Campaign } from '../../../core/models/crm/dm';
import { Employee } from '../../../core/models/hr/employee';
import { HrService } from '../../../core/services/hr.service';
declare var bootstrap: any;
@Component({
  selector: 'app-dm-projects',
  templateUrl: './dm-projects.component.html',
  styleUrl: './dm-projects.component.css',
  providers: [MessageService]
})
export class DmProjectsComponent {
  userName: string = '';
  get today(): string {
    const date = new Date();
    const dateStr = date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
    const timeStr = date.toLocaleTimeString('ar-EG', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true
    });
    return `${dateStr} - الساعة ${timeStr}`;
  }
  //
  isEditMode: boolean = false;
  currentProjectId: number | null = null;
  isFilter: boolean = false;
  //
  campaigns: Campaign[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  allCustomers: Customers[] = [];
  allResponsibles: Employee[] = [];
  //
  contractForm!: FormGroup;
  campaignForm!: FormGroup;
  spendForm!: FormGroup;
  //
  selectedFiles: File[] = [];
  //
  selectedContract: any = null;
  selectedCampaign: any;
  contractCampaigns: any[] = [];
  //
  //filter
  filtercampaigns: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;

  constructor(private fb: FormBuilder, private projectService: ProjectsService, private sysSettingsService: SysSettingsService, private messageService: MessageService, private hrService: HrService) {
    this.contractForm = this.fb.group({
      customerId: [null, Validators.required],
      firstContractDate: [null, Validators.required],
      contractFrom: [this.formatDate(new Date()), Validators.required],
      contractTo: [null, Validators.required],
      managementFees: [0, [Validators.required, Validators.min(0)]],
      adsBudget: [0, [Validators.required, Validators.min(0)]],
      responsibleId: [null, Validators.required],
      socialLinks: this.fb.array([]),
      attachments: this.fb.array([]),
    });

    this.campaignForm = this.fb.group({
      clientCampaignId: [null, Validators.required],
      name: ['', Validators.required],
      campaignNumber: ['', Validators.required],
      type: ['Awareness', Validators.required],
      dailyCost: [0, [Validators.required, Validators.min(0)]],
      startDate: [new Date().toISOString().split('T')[0], Validators.required],
      endDate: [null],
      campaignBudgetBeforeTax: [0, [Validators.required, Validators.min(0)]],
    });

    this.spendForm = this.fb.group({
      additionalSpent: [0, [Validators.required, Validators.min(0)]],
      additionalPaid: [0, [Validators.required, Validators.min(0)]],
      asOfDate: [new Date().toISOString().split('T')[0], Validators.required]
    });

    this.addSocialLink();
  }
  private formatDate(date: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');
    const yyyy = date.getFullYear();
    const MM = pad(date.getMonth() + 1);
    const dd = pad(date.getDate());
    return `${yyyy}-${MM}-${dd}`;
  }

  get socialLinks(): FormArray {
    return this.contractForm.get('socialLinks') as FormArray;
  }

  addSocialLink() {
    this.socialLinks.push(this.fb.group({ link: ['', Validators.required] }));
  }

  removeSocialLink(index: number) {
    if (this.socialLinks.length > 1) {
      this.socialLinks.removeAt(index);
    }
    else {
      return;
    }
  }
  get attachments(): FormArray {
    return this.contractForm.get('attachments') as FormArray;
  }

  ngOnInit(): void {
    this.loadProjects();
    this.loadFormData();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });
  }
  loadProjects() {
    this.projectService.getCampaignContracts(this.currentPage, this.pageSize, this.searchTerm).subscribe((res: any) => {
      this.campaigns = res.result;
      this.totalCount = res.result.totalCount;
      console.log('Projects', this.campaigns);
      if (!this.filtersInitialized) {
        const responsibleNames = Array.from(new Set(this.campaigns.map((t: { responsibleName: any; }) => t?.responsibleName).filter(Boolean)));
        this.filtersConfig = [
          { key: 'responsibleName', type: 'select', label: 'المسؤول', options: responsibleNames.map(s => ({ name: s, value: s })) },
        ];

        this.filtersConfig.forEach(f => {
          if (!this.filterForm.contains(f.key)) {
            this.filterForm.addControl(f.key, this.fb.control(''));
          }
        });

        this.filtersInitialized = true;
      }
    });
  }

  openContractDetails(contractId: number) {
    this.projectService.getCampaignContractById(contractId).subscribe({
      next: (res: any) => {
        this.selectedContract = res.result;

        this.projectService.getCampaignsByContractId(contractId).subscribe({
          next: (res2: any) => {
            this.contractCampaigns = res2.result;

            const modal = new bootstrap.Modal(document.getElementById('contractDetailsModal')!);
            modal.show();
          },
          error: (err) => {
            console.error('خطأ أثناء تحميل الحملات:', err);
          }
        });
      },
      error: (err) => {
        console.error('خطأ أثناء تحميل بيانات التعاقد:', err);
      }
    });
  }

  trackByProject(index: number, project: any): number {
    return project.id;
  }

  loadFormData() {
    this.sysSettingsService.getCustomers(1, 100, '', true).subscribe((res: any) => {
      this.allCustomers = res.result.data;
      console.log('Customers', this.allCustomers);
    })
    this.hrService.getEmployees(1, 100, '', true).subscribe((res: any) => {
      this.allResponsibles = res.result.data.filter((e: any) => e.jobDepartmentName === 'التسويق');
      console.log('Responsibles', this.allResponsibles);
    })
  }


  addContract() {
    if (this.contractForm.invalid) return;
    const formValue = this.contractForm.value;
    const attachments = this.selectedFiles.map(file => ({
      fileName: file.name,
      filePath: '',
      size: file.size,
      contentType: file.type || ''
    }));

    const contractData = {
      customerId: formValue.customerId,
      responsibleId: formValue.responsibleId,
      firstContractDate: new Date(formValue.firstContractDate).toISOString(),
      contractFrom: new Date(formValue.contractFrom).toISOString(),
      contractTo: new Date(formValue.contractTo).toISOString(),
      managementFees: formValue.managementFees,
      adsBudget: formValue.adsBudget,
      socialLinks: formValue.socialLinks.map((s: any) => s.link),
      attachments: attachments
    };
    console.log('Form : ', contractData);
    this.projectService.addCampaignContract(contractData).subscribe({
      next: (res) => {
        console.log('تم إضافة التعاقد بنجاح', res);
        this.messageService.add({
          severity: 'success',
          summary: 'عملية ناجحة',
          detail: 'تم إضافة التعاقد بنجاح',
          life: 3000
        });
        this.contractForm.reset();
        this.selectedFiles = [];
        this.loadProjects();
      },
      error: (err) => {
        console.error('خطأ أثناء إضافة التعاقد:', err);
        this.messageService.add({
          severity: 'error',
          summary: 'حدث خطأ',
          detail: 'حدث خطأ أثناء إضافة التعاقد',
          life: 3000
        });
      }
    });
  }


  addCampaign() {
    if (this.campaignForm.invalid) return;

    const formValue = this.campaignForm.value;

    const campaignData = {
      clientCampaignId: formValue.clientCampaignId,
      name: formValue.name,
      campaignNumber: formValue.campaignNumber,
      type: formValue.type,
      dailyCost: formValue.dailyCost,
      startDate: formValue.startDate,
      endDate: formValue.endDate,
      campaignBudgetBeforeTax: formValue.campaignBudgetBeforeTax
    };

    this.projectService.addCampaign(campaignData).subscribe({
      next: (res) => {
        console.log('تم إضافة الحملة بنجاح', res);
        this.messageService.add({
          severity: 'success',
          summary: 'عملية ناجحة',
          detail: 'تم إضافة الحملة بنجاح',
          life: 3000
        });
        this.campaignForm.reset();
      },
      error: (err) => {
        console.error('خطأ أثناء إضافة الحملة:', err);
        this.messageService.add({
          severity: 'error',
          summary: 'حدث خطأ',
          detail: 'حدث خطأ أثناء إضافة الحملة',
          life: 3000
        });
      }
    });
  }

  editProject(id: number) {
  }
  deleteProject(id: number) {
  }
  // pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadProjects();
  }
  search() {
    this.currentPage = 1;
    this.loadProjects();
  }
  get math() {
    return Math;
  }
  // Helpers
  onFileSelected(event: any) {
    const files = event.target.files as FileList;
    for (let i = 0; i < files.length; i++) {
      const file = files[i];
      this.attachments.push(
        this.fb.group({
          fileName: [file.name],
          filePath: [''],
          size: [file.size],
          contentType: [file.type]
        })
      );
    }
  }
  getTotal(key: string): number {
    return this.contractCampaigns.reduce((sum, item) => sum + (item[key] || 0), 0);
  }

  openSpendModal(campaign: any) {
    this.selectedCampaign = campaign;

    this.spendForm.reset({
      additionalSpent: 0,
      additionalPaid: 0,
      asOfDate: new Date().toISOString().split('T')[0]
    });

    const modal = new bootstrap.Modal(document.getElementById('spendModal')!);
    modal.show();
  }

  submitSpend() {
    if (this.spendForm.invalid || !this.selectedCampaign) return;

    const payload = {
      ...this.spendForm.value,
      asOfDate: new Date(this.spendForm.value.asOfDate).toISOString()
    };

    this.projectService.updateSpent(this.selectedCampaign.id, payload).subscribe({
      next: (res) => {
        console.log('تم تحديث الإنفاق:', res);
        this.messageService.add({
          severity: 'success',
          summary: 'عملية ناجحة',
          detail: 'تم تحديث الإنفاق بنجاح',
          life: 3000
        });

        const modal = bootstrap.Modal.getInstance(document.getElementById('spendModal')!);
        modal?.hide();
      },
      error: (err) => {
        console.error('خطأ أثناء تحديث الإنفاق:', err);
        this.messageService.add({
          severity: 'error',
          summary: 'حدث خطأ',
          detail: 'حدث خطأ أثناء تحديث الإنفاق',
          life: 3000
        });
      }
    });
  }

  closeCampaign(campaign: any) {
    const payload = {
      endDate: new Date().toISOString()
    };

    this.projectService.updateClose(campaign.id, payload).subscribe({
      next: (res) => {
        console.log('تم إغلاق الحملة:', res);
        this.messageService.add({
          severity: 'success',
          summary: 'عملية ناجحة',
          detail: 'تم إغلاق الحملة بنجاح',
          life: 3000
        });
      },
      error: (err) => {
        console.error('خطأ أثناء إغلاق الحملة:', err);
        this.messageService.add({
          severity: 'error',
          summary: 'حدث خطأ',
          detail: 'حدث خطأ أثناء إغلاق الحملة',
          life: 3000
        });
      }
    });
  }

  generateProjectPDFById(id: number) {
  }
  resetForm() {
    this.contractForm.reset();
    this.campaignForm.reset();
    this.attachments.clear();
    this.selectedFiles = [];
  }

  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filtercampaigns = this.campaigns.filter((campaign: any) => {
      let matches = true;

      if (filters['responsibleName']) {
        matches = matches && campaign.responsibleName === filters['responsibleName'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
