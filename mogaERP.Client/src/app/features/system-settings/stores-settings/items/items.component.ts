import { Component, EventEmitter, inject, Output, signal } from '@angular/core';
import { MessageService } from 'primeng/api';
import { SysSettingsService } from '../../../../core/services/sys-settings.service';
import { Items } from '../../../../core/models/system-settings/item';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
import { forkJoin } from 'rxjs';
declare var bootstrap: any;

@Component({
  selector: 'app-items',
  templateUrl: './items.component.html',
  styleUrl: './items.component.css',
  providers: [MessageService],
})
export class ItemsComponent {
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
  currentItemId!: any;
  isFilter: boolean = false;
  //
  items: Items[] = [];
  groups: any[] = [];
  units: any[] = [];
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  //filter
  filteritems: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  itemForm!: FormGroup;
  openingBalanceForm!: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private service: SysSettingsService,
    private messageService: MessageService,
    private fb: FormBuilder
  ) {
    this.itemForm = this.fb.group({
      name: [null, Validators.required],
      orderLimit: [null, Validators.required],
      cost: [null, Validators.required],
      type: ['', Validators.required],
      salesTax: [null, Validators.required],
      price: [null, Validators.required],
      hasBarcode: [true, Validators.required],
      unitId: [null, Validators.required],
      groupId: [null, Validators.required],
      hasExpiryDate: [false, Validators.required],
    });
    this.openingBalanceForm = this.fb.group({
      itemId: [null],
      openingBalance: [null, Validators.required],
      productionDate: [null],
      expiryDate: [null],
    });
  }
  ngOnInit(): void {
    this.loadItems();
    this.loadAnotherData();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
    this.openingBalanceForm.get('itemId')?.valueChanges.subscribe((itemId) => {
      if (itemId) {
        this.loadItemDetails(itemId);
      } else {
        this.hasExpiryDate = false;
      }
    });
  }
  // CRUD
  loadAnotherData() {
    forkJoin({
      groups: this.service.getAllItemsGroups(),
      units: this.service.getAllItemsUnits(1, 100, '', true),
    }).subscribe({
      next: (res: any) => {
        this.groups = res.groups.result;
        this.units = res.units.result;
      },
      error: () => {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'فشل في تحميل الأصناف',
        });
      },
    });
  }
  loadItems() {
    this.loading.set(true);
    this.service
      .getAllItems(this.currentPage, this.pageSize, this.searchTerm, true)
      .subscribe({
        next: (res: any) => {
          this.items = res.result.data;
          this.totalCount = res.result.totalCount;
          this.loading.set(false);
          if (!this.filtersInitialized) {
            const groupNames = Array.from(
              new Set(
                this.items
                  .map((t: { groupName: any }) => t?.groupName)
                  .filter(Boolean)
              )
            );
            this.filtersConfig = [
              {
                key: 'groupName',
                type: 'select',
                label: 'مجموعة الأصناف',
                options: groupNames.map((s) => ({ name: s, value: s })),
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
        error: () => {
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: 'فشل في تحميل الأصناف',
          });
          this.loading.set(false);
        },
      });
  }

  addItem() {
    if (this.itemForm.invalid) {
      this.itemForm.markAllAsTouched();
      return;
    }
    const rawForm = this.itemForm.value;
    const formData = {
      name: rawForm.name,
      orderLimit: Number(rawForm.orderLimit),
      cost: Number(rawForm.cost),
      salesTax: Number(rawForm.salesTax),
      price: Number(rawForm.price),
      type: rawForm.type,
      hasBarcode: rawForm.hasBarcode === true || rawForm.hasBarcode === 'true',
      unitId: rawForm.unitId,
      groupId: Number(rawForm.groupId),
      hasExpiryDate:
        rawForm.hasExpiryDate === true || rawForm.hasExpiryDate === 'true',
    };
    if (this.isEditMode && this.currentItemId) {
      this.service.updateItem(this.currentItemId, formData).subscribe({
        next: (res) => {
          console.log('تم تعديل الصنف:', res);
          this.loadItems();
          this.itemForm.reset();
          this.isEditMode = false;
          this.currentItemId = null;
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل الصنف بنجاح',
          });
          setTimeout(() => {
            const modalElement = document.getElementById('addItemModal');
            if (modalElement) {
              const modalInstance = bootstrap.Modal.getInstance(modalElement);
              modalInstance?.hide();
            }
            this.resetForm();
          }, 1000);
        },
        error: (err) => {
          console.error('خطأ أثناء التعديل:', err);
        },
      });
    } else {
      this.service.addItem(formData).subscribe({
        next: (res: any) => {
          console.log('تم إضافة الصنف:', res);
          this.loadItems();
          console.log(JSON.stringify(formData));
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة الصنف بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة الصنف',
            });
          }
          this.itemForm.reset();
        },
        error: (err) => {
          console.error('خطأ أثناء الإضافة:', err);
        },
      });
    }
  }
  itemRes: any;
  editItem(id: number) {
    this.isEditMode = true;
    this.currentItemId = id;
    this.service.getItemById(id).subscribe({
      next: (itemData: any) => {
        console.log(itemData);
        this.itemRes = itemData.result;
        this.itemForm.patchValue({
          name: this.itemRes.name || '',
          unitId: this.itemRes.unitId,
          groupId: this.itemRes.groupId,
          orderLimit: this.itemRes.orderLimit,
          cost: this.itemRes.cost,
          salesTax: this.itemRes.salesTax,
          price: this.itemRes.price,
          hasBarcode: this.itemRes.hasBarcode,
          type: this.itemRes.type,
          hasExpiryDate: this.itemRes.hasExpiryDate,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addItemModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الصنف:', err);
      },
    });
  }

  deleteItem(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا الصنف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteItem(id).subscribe({
          next: (res: any) => {
            this.loadItems();
            this.messageService.add({
              severity: 'success',
              summary: 'تم حذف الصنف',
              detail: res?.message || 'تم حذف الصنف بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: err?.error?.message || 'حدث خطأ أثناء الحذف',
            });
          },
        });
      }
    });
  }

  restoreItem(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذا الصنف؟',
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteItem(id).subscribe({
          next: (res: any) => {
            this.loadItems();
            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: res?.message || 'تم استعادة الصنف بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الاستعادة:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: err?.error?.message || 'حدث خطأ أثناء الاستعادة',
            });
          },
        });
      }
    });
  }

  hasExpiryDate = false;
  selectedItem: any = null;
  selectedItemId!: number;
  openOpeningBalanceModal(item: any) {
    this.selectedItem = item;
    this.selectedItemId = item.id;

    this.openingBalanceForm.patchValue({
      itemId: item.id,
      openingBalance: null,
      productionDate: null,
      expiryDate: null,
    });

    const modal = document.getElementById('addOpeningBalanceModal');
    if (modal) {
      const modalInstance = new bootstrap.Modal(modal);
      modalInstance.show();
    }
  }
  addOpeningBalance() {
    this.selectedItemId = this.selectedItem.id;
    if (this.openingBalanceForm.invalid) return;

    this.service
      .addOpeningBalance(this.selectedItemId, this.openingBalanceForm.value)
      .subscribe({
        next: (res) => {
          console.log('تم إضافة الرصيد الافتتاحي:', res);
          this.loadItems();
          this.resetForm();
          this.messageService.add({
            severity: 'success',
            summary: 'تم الإضافة بنجاح',
            detail: 'تم إضافة الرصيد الافتتاحي بنجاح',
          });
        },
        error: (err) => {
          console.error('فشل إضافة الرصيد الافتتاحي:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: 'فشل إضافة الرصيد الافتتاحي',
          });
        },
      });
  }
  // pagination handlers
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadItems();
  }

  search() {
    this.currentPage = 1;
    this.loadItems();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadItems();
  }
  //
  resetForm() {
    this.itemForm.reset();
    this.openingBalanceForm.reset();
    this.currentItemId = null;
    this.isEditMode = false;
    this.hasExpiryDate = false;
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filteritems = this.items.filter((item: any) => {
      let matches = true;

      if (filters['groupName']) {
        matches = matches && item.groupName === filters['groupName'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
  loadItemDetails(itemId: number) {
    this.service.getItemById(itemId).subscribe({
      next: (res: any) => {
        const item = res.result;
        this.hasExpiryDate = item.hasExpiryDate;
        if (!this.hasExpiryDate) {
          this.openingBalanceForm.patchValue({
            productionDate: null,
            expiryDate: null,
          });
        }
      },
      error: (err) => {
        console.error('فشل في تحميل بيانات الصنف:', err);
        this.hasExpiryDate = false;
      },
    });
  }
}
