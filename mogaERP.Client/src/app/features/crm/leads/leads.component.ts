import { Component, EventEmitter, Output } from '@angular/core';
import { Lead } from '../../../core/models/crm/laed';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CrmService } from '../../../core/services/crm.service';
import { MessageService } from 'primeng/api';
import { SettingsService } from '../../../core/services/settings.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { HrService } from '../../../core/services/hr.service';
declare var bootstrap: any;
@Component({
  selector: 'app-leads',
  templateUrl: './leads.component.html',
  styleUrl: './leads.component.css',
  providers: [MessageService]
})
export class LeadsComponent {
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
  currentLeadId: number | null = null;
  isFilter: boolean = false;
  //
  leads: Lead[] = [];
  users: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  leadForm!: FormGroup;
  importForm!: FormGroup;
  //
  leadData: any;
  //filter
  filterleads: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;
  constructor(private fb: FormBuilder, private crmService: CrmService, private messageService: MessageService, private hrService: HrService) {
    this.leadForm = this.fb.group({
      businessDomain: ['', Validators.required], // التخصص بتاعه في شغله
      nationalId: ['', Validators.pattern(/^[0-9]{14}$/)],
      phoneNumber: ['', [Validators.required, Validators.pattern(/^[0-9]{10}$/)]],
      email: ['', [Validators.required, Validators.email]],
      companyName: ['', Validators.required],
      ownerId: ['', Validators.required], // المسؤول بتاعه في شغله
      source: ['', Validators.required],
      legalName: ['', Validators.required],
      legalNameAr: ['', Validators.required],
      addressLine: [''],
      city: [''],
      country: ['']
    })
    this.importForm = this.fb.group({
      File: [null, Validators.required]
    });
  }
  ngOnInit(): void {
    this.loadLeads();
    this.loadUsers();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });
  }
  loadUsers() {
    this.hrService.getEmployees(1, 100, '').subscribe({
      next: (res: any) => {
        this.users = res.result.data;
        console.log('users', this.users);

      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
      }
    })
  }
  loadLeads() {
    this.crmService.getAllLeads(this.currentPage, this.pageSize, this.searchTerm).subscribe({
      next: (res) => {
        this.leads = res.result;
        this.totalCount = res.result.length;
        console.log(this.leads);
        if (!this.filtersInitialized) {
          const sources = Array.from(new Set(this.leads.map((t: { source: any; }) => t?.source).filter(Boolean)));
          const leadStatuses = Array.from(new Set(this.leads.map((t: { leadStatus: any; }) => t?.leadStatus).filter(Boolean)));

          this.filtersConfig = [
            {
              key: 'source',
              type: 'select',
              label: 'المصدر',
              options: sources.map(s => ({ name: s, value: s }))
            },
            {
              key: 'leadStatus',
              type: 'select',
              label: 'الحالة',
              options: leadStatuses.map(p => ({
                name: p === 'Rejected' ? 'تم رفضه' : p === 'Approved' ? 'تم قبوله' : p,
                value: p
              }))
            }
          ];


          this.filtersConfig.forEach(f => {
            if (!this.filterForm.contains(f.key)) {
              this.filterForm.addControl(f.key, this.fb.control(''));
            }
          });

          this.filtersInitialized = true;
        }
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
      }
    })
  }
  trackByLead(index: number, lead: Lead) {
    return lead.id;
  }
  acceptLead(id: number) {
    this.crmService.updateLead(id, 'Approved').subscribe({
      next: (res) => {
        this.messageService.add({ severity: 'success', summary: 'تم', detail: 'تم قبول العميل المحتمل بنجاح' });
        this.loadLeads();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء قبول العميل المحتمل' });
      }
    })
  }
  rejectLead(id: number) {
    this.crmService.updateLead(id, 'Rejected').subscribe({
      next: (res) => {
        this.messageService.add({ severity: 'success', summary: 'تم', detail: 'تم رفض العميل المحتمل بنجاح' });
        this.loadLeads();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء رفض العميل المحتمل' });
      }
    })
  }
  deleteLead(id: number) {
    this.crmService.deleteLead(id).subscribe({
      next: (res) => {
        this.messageService.add({ severity: 'success', summary: 'تم', detail: 'تم حذف العميل المحتمل بنجاح' });
        this.loadLeads();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء حذف العميل المحتمل' });
      }
    })
  }
  onFileSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.importForm.get('File')?.setValue(file);
    }
  }
  addLead() {
    this.crmService.addLead(this.leadForm.value).subscribe({
      next: (res) => {
        // this.messageService.add({ severity: 'success', summary: 'تم', detail: 'تم إضافة العميل المحتمل بنجاح' });
        this.loadLeads();
        console.log(res);
        this.resetForm();
        const modalElement = document.getElementById('addLeadModal');
        if (modalElement) {
          const modalInstance = bootstrap.Modal.getInstance(modalElement);
          modalInstance?.hide();
        }
      },
      error: (err) => {
        const errorMessage =
          err?.error?.message ||
          err?.error ||
          'حدث خطأ غير متوقع أثناء إضافة العميل المحتمل';
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: errorMessage,
        });
        console.error('Error adding lead:', err);
      },
    })
  }
  importLead() {
    const file = this.importForm.get('File')?.value;
    if (!file) {
      this.messageService.add({ severity: 'warn', summary: 'تنبيه', detail: 'الرجاء اختيار ملف أولاً' });
      return;
    }

    const formData = new FormData();
    formData.append('File', file);

    this.crmService.importLead(formData).subscribe({
      next: (res) => {
        console.log(res);
        this.messageService.add({ severity: 'success', summary: 'تم', detail: 'تم رفع الملف بنجاح' });
        this.loadLeads();
        this.importForm.reset();
        const fileInput = document.querySelector('input[type="file"]') as HTMLInputElement;
        if (fileInput) fileInput.value = '';
      },
      error: (err) => {
        console.error(err);
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error?.message || 'حدث خطأ أثناء الرفع' });
      }
    });
  }

  // Pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadLeads();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadLeads();
  }
  // Helpers
  getStatusDotClass(status: string): string {
    switch (status) {
      case 'Approved':
        return 'bg-success';
      case 'Rejected':
        return 'bg-danger';
      case 'Pending':
        return 'bg-warning';
      default:
        return 'bg-secondary';
    }
  }
  getStatusName(status: string): string {
    switch (status) {
      case 'Approved':
        return 'تم قبوله';
      case 'Rejected':
        return 'تم رفضه';
      case 'Pending':
        return 'قيد الانتظار';
      default:
        return 'غير معروف';
    }
  }
  resetForm() {
    this.leadForm.reset();
    this.isEditMode = false;
    this.currentLeadId = null;
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterleads = this.leads.filter((lead: any) => {
      let matches = true;

      if (filters['source']) {
        matches = matches && lead.source === filters['source'];
      }
      if (filters['leadStatus']) {
        matches = matches && lead.leadStatus === filters['leadStatus'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
