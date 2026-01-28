import { Component, EventEmitter, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Store } from '../../../../core/models/system-settings/stores';
import { SysSettingsService } from '../../../../core/services/sys-settings.service';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
import { StoreType } from '../../../../core/models/system-settings/storeType';
import { FinanceService } from '../../../../core/services/finance.service';
declare var bootstrap: any;
@Component({
  selector: 'app-stores',
  templateUrl: './stores.component.html',
  styleUrl: './stores.component.css',
  providers: [MessageService],
})
export class StoresComponent {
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
  currentStoreId!: any;
  isFilter: boolean = false;
  //
  stores: Store[] = [];
  storeTypes: StoreType[] = [];
  accounts: any[] = [];
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  storesForm!: FormGroup;
  //
  //filter
  filterstores: any[] = [];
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
    private financeService: FinanceService,
    private messageService: MessageService
  ) {
    this.storesForm = this.fb.group({
      accountId: ['', Validators.required],
      name: ['', Validators.required],
      address: [''],
      phoneNumber: [''],
      storeTypeId: [null],
    });
  }
  ngOnInit(): void {
    this.loadStores();
    this.loadStoreTypes();
    this.loadAccounts();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }
  trackByStore(index: number, store: any): number {
    return store.id;
  }
  search() {
    this.currentPage = 1;
    this.loadStores();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadStores();
  }
  // CRUD
  loadStores() {
    this.service.getAllStores(this.searchTerm).subscribe({
      next: (res: any) => {
        this.stores = res.result;
        console.log('ddd', this.stores);
        if (!this.filtersInitialized) {
          const storeTypeNames = Array.from(
            new Set(
              this.stores
                .map((t: { storeTypeName: any }) => t?.storeTypeName)
                .filter(Boolean)
            )
          );
          this.filtersConfig = [
            {
              key: 'storeTypeName',
              type: 'select',
              label: 'نوع المخزن',
              options: storeTypeNames.map((s) => ({ name: s, value: s })),
            },
          ];

          this.filtersConfig.forEach((f) => {
            if (!this.filterForm.contains(f.key)) {
              this.filterForm.addControl(f.key, this.fb.control(''));
            }
          });

          this.filtersInitialized = true;
        }
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  loadStoreTypes() {
    this.service.getAllStoreTypes().subscribe({
      next: (res: any) => {
        this.storeTypes = res.result;
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  loadAccounts() {
    this.financeService.getAllAccounts().subscribe({
      next: (res: any) => {
        this.accounts = this.extractLeafAccounts(res.result);
      },
      error: (err) => {
        console.log(err);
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
  addStore() {
    if (this.storesForm.invalid) {
      this.storesForm.markAllAsTouched();
      return;
    }

    const formData = this.storesForm.value;

    if (this.isEditMode && this.currentStoreId !== null) {
      this.service.updateStore(this.currentStoreId, formData).subscribe({
        next: () => {
          this.loadStores();
          this.storesForm.reset();
          this.isEditMode = false;
          this.currentStoreId = null;
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل المخزن بنجاح',
          });
          setTimeout(() => {
            const modalElement = document.getElementById('addStoreModal');
            if (modalElement) {
              const modalInstance = bootstrap.Modal.getInstance(modalElement);
              modalInstance?.hide();
            }
            this.resetForm();
          }, 1000);
        },
        error: (err) => {
          console.error('فشل التعديل:', err);
        },
      });
    } else {
      this.service.addStore(formData).subscribe({
        next: (res: any) => {
          this.loadStores();
          this.storesForm.reset();
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة المخزن بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة المخزن',
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  store!: any;
  editStore(id: number) {
    this.isEditMode = true;
    this.currentStoreId = id;

    this.service.getStoreById(id).subscribe({
      next: (data: any) => {
        this.store = data.result;
        this.storesForm.patchValue({
          accountId: this.store.accountId,
          name: this.store.name,
          code: this.store.code,
          storeTypeId: this.store.storeTypeId,
          address: this.store.address,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addStoreModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الخزنة:', err);
      },
    });
  }
  deleteStore(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا المخزن؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteStore(id).subscribe({
          next: (res: any) => {
            this.loadStores();
            this.messageService.add({
              severity: 'success',
              summary: 'تم حذف المخزن بنجاح',
              detail: res?.message || 'تم حذف العميل بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: err?.userMessage || 'حدث خطأ أثناء عملية الحذف',
            });
          },
        });
      }
    });
  }

  restoreStore(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذا المخزن؟',
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteStore(id).subscribe({
          next: () => {
            this.loadStores();
            this.messageService.add({
              severity: 'success',
              summary: 'تم استعادة المخزن بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الاستعادة:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الاستعادة',
            });
          },
        });
      }
    });
  }

  // Paginatoin helpers
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadStores();
  }
  //
  resetForm() {
    this.storesForm.reset();
    this.isEditMode = false;
  }
  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterstores = this.stores.filter((store: any) => {
      let matches = true;

      if (filters['storeTypeName']) {
        matches = matches && store.storeTypeName === filters['storeTypeName'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
