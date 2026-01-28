import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { signal } from '@angular/core';
import { Provider } from '../../../core/models/system-settings/providers';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
import { FinanceService } from '../../../core/services/finance.service';
declare var bootstrap: any;
@Component({
  selector: 'app-providers',
  templateUrl: './providers.component.html',
  styleUrl: './providers.component.css',
  providers: [MessageService],
})
export class ProvidersComponent implements OnInit {
  userName: string = '';
  get today(): string {
    const date = new Date();
    const dateStr = date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric',
    });
    const timeStr = date.toLocaleTimeString('ar-EG', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true,
    });
    return `${dateStr} - الساعة ${timeStr}`;
  }
  //
  isEditMode: boolean = false;
  currentProviderId!: any;
  isFilter: boolean = false;
  //
  providers!: any;
  accounts: any[] = [];
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  providersForm: FormGroup;
  //
  //filter
  filterproviders: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private service: SysSettingsService,
    private toastService: MessageService,
    private financialService: FinanceService
  ) {
    this.providersForm = this.fb.group({
      accountId: [null, Validators.required],
      name: [null, Validators.required],
      address: [null, Validators.required],
      responsibleName1: [null, Validators.required],
      responsibleName2: [null],
      phone1: [
        null,
        [Validators.required, Validators.pattern('^\\+?[0-9]{11}$')],
      ],
      phone2: [null, [Validators.pattern('^\\+?[0-9]{11}$')]],
      taxNumber: [
        null,
        [Validators.required, Validators.pattern('^[0-9]{9}$')],
      ],
      job: [null],
      fax1: [null],
      fax2: [null],
      email: ['', [Validators.required, Validators.email]],
      website: [null],
      notes: [null],
      paymentType: ['Cash', Validators.required],
      creditLimit: [null],
    });
  }
  ngOnInit(): void {
    this.loadProviders();
    this.loadAccounts();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }
  trackByProvider(index: number, provider: any): number {
    return provider.id;
  }
  search() {
    this.currentPage = 1;
    this.loadProviders();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadProviders();
  }
  // CRUD
  loadProviders() {
    this.service
      .getAllProviders(this.currentPage, this.pageSize, this.searchTerm, true)
      .subscribe((res) => {
        this.providers = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log(this.providers);
        if (!this.filtersInitialized) {
          const responsibleNames = Array.from(
            new Set(
              this.providers
                .map((t: { responsibleName1: any }) => t?.responsibleName1)
                .filter(Boolean)
            )
          );
          this.filtersConfig = [
            {
              key: 'responsibleName1',
              type: 'select',
              label: 'الموظف المسئول',
              options: responsibleNames.map((s) => ({ name: s, value: s })),
            },
          ];

          this.filtersConfig.forEach((f) => {
            if (!this.filterForm.contains(f.key)) {
              this.filterForm.addControl(f.key, this.fb.control(''));
            }
          });

          this.filtersInitialized = true;
        }
      });
  }

  loadAccounts() {
    this.financialService.getAllAccounts().subscribe({
      next: (data: any) => {
        const allAccounts = data?.result || [];
        this.accounts = allAccounts.filter(
          (acc: any) =>
            acc.parentAccountName === 'الموردين' ||
            acc.parentAccountName === 'الموردون'
        );
        console.log('Accounts:', this.accounts);
      },
      error: (err) => {
        console.error('Error loading accounts:', err);
      },
    });
  }

  extractLeafAccounts(nodes: any[]): any[] {
    let result: any[] = [];

    for (const node of nodes) {
      if (node.isParent === false) {
        result.push(node);
      }
      if (node.children && node.children.length > 0) {
        result = result.concat(this.extractLeafAccounts(node.children));
      }
    }
    return result;
  }

  addProvider() {
    if (this.providersForm.invalid) {
      this.providersForm.markAllAsTouched();
      return;
    }

    const formData = this.providersForm.value;

    if (this.isEditMode && this.currentProviderId) {
      this.service.updateProvider(this.currentProviderId, formData).subscribe({
        next: () => {
          this.loadProviders();
          this.providersForm.reset();
          this.isEditMode = false;
          this.currentProviderId = null;
          this.toastService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
          });
        },
        error: (err) => {
          console.error('فشل التعديل:', err);
          this.toastService.add({
            severity: 'error',
            summary: 'فشل التعديل',
          });
        },
      });
    } else {
      this.service.addProvider(formData).subscribe({
        next: () => {
          this.loadProviders();
          this.providersForm.reset();
          this.toastService.add({
            severity: 'success',
            summary: 'تم الإضافة بنجاح',
          });
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.toastService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
          });
        },
      });
    }
  }
  providerData!: any;
  editProvider(id: number) {
    this.isEditMode = true;
    this.currentProviderId = id;

    this.service.getProviderById(id).subscribe({
      next: (data: any) => {
        console.log(data);
        this.providerData = data.result;
        console.log(this.providerData);
        this.providersForm.patchValue(this.providerData);
        const modal = new bootstrap.Modal(
          document.getElementById('addProviderModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المورد:', err);
      },
    });
  }
  deleteProvider(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا المورد؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteProvider(id).subscribe({
          next: (res: any) => {
            const provider = this.providers.find((p: any) => p.id === id);
            if (provider) provider.isDeleted = true;

            this.toastService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: res?.message || 'تم حذف المورد بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: err?.userMessage || 'حدث خطأ أثناء عملية الحذف',
            });
          },
        });
      }
    });
  }

  restoreProvider(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذا المورد؟',
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteProvider(id).subscribe({
          next: (res: any) => {
            const provider = this.providers.find((p: any) => p.id === id);
            if (provider) provider.isDeleted = false;

            this.toastService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: res?.message || 'تم استعادة المورد بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الاستعادة:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: err?.userMessage || 'حدث خطأ أثناء عملية الاستعادة',
            });
          },
        });
      }
    });
  }

  openAddProvidersModal() {
    this.providersForm.reset();
    this.providersForm.markAsPristine();
    this.providersForm.markAsUntouched();
    this.isEditMode = false;
    this.currentProviderId = null;

    const modal = new bootstrap.Modal(
      document.getElementById('addProviderModal')!
    );
    modal.show();
  }
  // Paginatoin helpers
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadProviders();
  }
  //
  resetForm() {
    this.providersForm.reset();
    this.isEditMode = false;
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterproviders = this.providers.filter((provider: any) => {
      let matches = true;

      if (filters['responsibleName1']) {
        matches =
          matches && provider.responsibleName1 === filters['responsibleName1'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
