import {
  ChangeDetectorRef,
  Component,
  EventEmitter,
  Output,
} from '@angular/core';
import { MessageService } from 'primeng/api';
import { ReciptPermission } from '../../../core/models/inventory/reciptPermissions';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { InventoryService } from '../../../core/services/inventory.service';
import Swal from 'sweetalert2';
import { forkJoin } from 'rxjs';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { PurchaseService } from '../../../core/services/purchase.service';
import {
  Item,
  PurchaseOrder,
} from '../../../core/models/purchase/purchase-order';
import { Store } from '../../../core/models/system-settings/stores';
import { Provider } from '../../../core/models/system-settings/providers';
import { Items } from '../../../core/models/system-settings/item';
import html2pdf from 'html2pdf.js';
import { todayDateValidator } from '../../../core/validators/today-validator';
declare var bootstrap: any;
@Component({
  selector: 'app-recipt-permissions',
  templateUrl: './recipt-permissions.component.html',
  styleUrl: './recipt-permissions.component.css',
  providers: [MessageService],
})
export class ReciptPermissionsComponent {
  userName: string = sessionStorage.getItem('fullName') || '';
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
  currentReciptPermissionId: number | null = null;
  isFilter: boolean = false;
  //
  reciptPermissions: ReciptPermission[] = [];
  //
  allItems: Items[] = [];
  allStores: Store[] = [];
  allSuppliers: Provider[] = [];
  purchaseOrders: PurchaseOrder[] = [];
  //
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  get math() {
    return Math;
  }
  role = sessionStorage.getItem('role') || '';
  //
  addPermissionForm!: FormGroup;
  //filter
  filterreciptPermissions: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  selectedReciptPermission: any = null;
  //
  userRole: string | null = null;

  constructor(
    private fb: FormBuilder,
    private messageService: MessageService,
    private inventoryService: InventoryService,
    private systemService: SysSettingsService,
    private purchaseService: PurchaseService,
    private cdr: ChangeDetectorRef,
  ) {
    this.addPermissionForm = this.fb.group({
      documentNumber: ['', Validators.required],
      permissionDate: [
        this.formatDateTimeLocal(new Date()),
        [Validators.required, todayDateValidator],
      ],
      storeId: [null, Validators.required],
      targetId: [null, Validators.required],
      receiptType: ['Supplier', Validators.required],
      purchaseOrderId: [null],
      notes: [''],
      items: this.fb.array([this.createItemGroup()]),
    });
  }
  private formatDateTimeLocal(date: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');
    const yyyy = date.getFullYear();
    const MM = pad(date.getMonth() + 1);
    const dd = pad(date.getDate());
    const hh = pad(date.getHours());
    const mm = pad(date.getMinutes());

    return `${yyyy}-${MM}-${dd}T${hh}:${mm}`;
  }
  ngOnInit(): void {
    this.loadReciptPermissions();
    this.loadFormData();
    this.setupQuotationSelectionListener();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }

  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      unit: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
      unitPrice: [1, [Validators.required, Validators.min(1)]],
      totalPrice: [''],
      batchNumber: [''],
      productionDate: [''],
      expiryDate: [''],
    });
  }

  get items(): FormArray {
    return this.addPermissionForm.get('items') as FormArray;
  }

  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }

  trackByReciptPermission(
    index: number,
    reciptPermission: ReciptPermission,
  ): number {
    return reciptPermission.id;
  }
  //
  savedOrderData!: any;
  addNumber!: string;
  // CRUD
  loadReciptPermissions() {
    this.inventoryService
      .getReciptPermissions(
        this.currentPage,
        this.pageSize,
        this.searchTerm,
        'Id',
        true,
      )
      .subscribe((res: any) => {
        this.reciptPermissions = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log('Recipt Permissions:', this.reciptPermissions);
        if (!this.filtersInitialized) {
          const documentNumbers = Array.from(
            new Set(
              this.reciptPermissions
                .map((t: { documentNumber: any }) => t?.documentNumber)
                .filter(Boolean),
            ),
          );
          const isPaids = Array.from(
            new Set(
              this.reciptPermissions
                .map((t) => (t.isPaid ? 'مدفوع' : 'غير مدفوع'))
                .filter(Boolean),
            ),
          );

          this.filtersConfig = [
            {
              key: 'documentNumber',
              type: 'select',
              label: 'رقم المستند',
              options: documentNumbers.map((s) => ({ name: s, value: s })),
            },
            {
              key: 'isPaid',
              type: 'select',
              label: 'الحالة',
              options: [
                { name: 'مدفوع', value: true },
                { name: 'غير مدفوع', value: false },
              ],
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
  loadFormData() {
    forkJoin({
      allItems: this.systemService.getAllItems(1, 100, ''),
      allStores: this.systemService.getAllStores(''),
      allSuppliers: this.systemService.getAllProviders(1, 100, ''),
      purchaseOrders: this.purchaseService.getPurchaseOrders(1, 100, ''),
    }).subscribe((res: any) => {
      this.allItems = res.allItems.result.data.filter(
        (i: any) => i.isDeleted === false,
      );
      this.allStores = res.allStores.result.filter((i: any) => !i.isDeleted);
      this.allSuppliers = res.allSuppliers.result.data.filter(
        (i: any) => !i.isDeleted,
      );
      this.purchaseOrders = res.purchaseOrders.result.data.filter(
        (p: any) => p.isDeleted === false,
      );
      console.log(this.allItems);
      console.log(this.allStores);
      console.log(this.allSuppliers);
      console.log(this.purchaseOrders);
    });
  }

  addPermission() {
    if (this.addPermissionForm.invalid) {
      this.checkFormErrors(this.addPermissionForm);
      this.addPermissionForm.markAllAsTouched();
      return;
    }

    this.addNumber = this.addPermissionForm.value.documentNumber;
    const formData = this.addPermissionForm.value;

    const payload = {
      ...formData,
      receiptType: 'Supplier',
      targetId: formData.supplierId,
      items: formData.items.map((item: any) => ({
        itemId: item.id,
        quantity: item.quantity,
        unitPrice: item.unitPrice,
        totalPrice: item.totalPrice,
      })),
    };

    if (this.isEditMode && this.currentReciptPermissionId) {
      this.inventoryService
        .updateReciptPermission(this.currentReciptPermissionId, payload)
        .subscribe({
          next: () => {
            this.loadReciptPermissions();
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل',
              detail: 'تم التعديل بنجاح',
            });
            this.resetForm();
          },
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.inventoryService.addReciptPermission(formData).subscribe({
        next: (res: any) => {
          console.log('Full Data:', res);
          console.log('Form Data:', formData);

          if (
            !this.allItems?.length ||
            !this.allStores?.length ||
            !this.allSuppliers?.length
          ) {
            console.error('Required data not loaded');
            return;
          }

          const supplier = this.getSupplierName(formData.supplierId);
          const store = this.getStoreName(formData.storeId);

          const itemsWithNames = formData.items.map((item: any) => {
            const itemName = this.getItemName(item.id);
            const totalPrice = item.quantity * item.unitPrice;
            return { ...item, itemName, totalPrice };
          });

          const totalAmount = itemsWithNames.reduce(
            (sum: number, i: any) => sum + i.totalPrice,
            0,
          );

          this.savedOrderData = {
            ...formData,
            supplierName: supplier,
            storeName: store,
            items: itemsWithNames,
            totalAmount,
            accountingGuidanceName: res.result.accountingGuidanceName || '',
            restrictionNumber: res.result.restrictionNumber || '',
            number: res.result.number || '',
          };

          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            this.resetForm();
            this.loadReciptPermissions();
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
            console.log(formData);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          console.log(formData);
        },
      });
      this.loadReciptPermissions();
    }
  }

  permission!: any;
  editReciptPermission(id: number) {
    this.isEditMode = true;
    this.currentReciptPermissionId = id;

    this.inventoryService.getReciptPermissionById(id).subscribe({
      next: (data: any) => {
        this.permission = data.result;
        const itemsArray = this.addPermissionForm.get('items') as FormArray;
        itemsArray.clear();
        this.permission.items.forEach((item: any) => {
          itemsArray.push(
            this.fb.group({
              id: [item.id, Validators.required],
              quantity: [item.quantity, Validators.required],
              unitPrice: [item.unitPrice, Validators.required],
              totalPrice: [item.totalPrice, Validators.required],
            }),
          );
        });
        const permissionDate = this.permission.permissionDate;
        const formattedDate = permissionDate
          ? permissionDate.substring(0, 16)
          : null;
        this.addPermissionForm.patchValue({
          supplierId: this.permission.supplierId,
          documentNumber: this.permission.documentNumber,
          notes: this.permission.notes,
          storeId: this.permission.storeId,
          purchaseOrderId: this.permission.purchaseOrderId,
          permissionDate: formattedDate,
        });
        console.log('fd', this.permission.permissionDate);
        const modal = new bootstrap.Modal(
          document.getElementById('addReciptPermissionModal')!,
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الإستلام:', err);
      },
    });
  }

  deleteReciptPermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف إذن الإستلام؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.inventoryService.deleteReciptPermission(id).subscribe({
          next: () => {
            this.loadReciptPermissions();
          },
          error: (err) => {
            console.error('فشل حذف إذن الإستلام:', err);
          },
        });
      }
    });
  }
  restoreReciptPermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من استعادة إذن الإستلام؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.inventoryService.deleteReciptPermission(id).subscribe({
          next: () => {
            this.loadReciptPermissions();
          },
          error: (err) => {
            console.error('فشل استعادة إذن الإستلام:', err);
          },
        });
      }
    });
  }

  generateReceiptPermissionPDFById(id: number) {
    this.inventoryService.getReciptPermissionById(id).subscribe({
      next: (res: any) => {
        this.savedOrderData = res.result;
        console.log(this.savedOrderData);
        setTimeout(() => {
          const element = document.getElementById('printableReciptPermission');
          if (!element) return;
          document.body.classList.add('print-mode');
          if (element) {
            const opt = {
              margin: 0,
              filename:
                'إذن_استلام_رقم_ ' +
                this.savedOrderData.permissionNumber +
                '.pdf',
              image: { type: 'jpeg' as const, quality: 0.98 },
              html2canvas: { scale: 2 },
              jsPDF: {
                unit: 'in',
                format: 'a4',
                orientation: 'portrait' as const,
              },
            };
            html2pdf()
              .set(opt)
              .from(element)
              .save()
              .then(() => {
                document.body.classList.remove('print-mode');
                element.classList.add('d-none');
              })
              .catch(() => {
                document.body.classList.remove('print-mode');
                element.classList.add('d-none');
              });
          }
        }, 500);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الإستلام:', err);
      },
    });
  }

  // Helpers

  setupQuotationSelectionListener() {
    this.addPermissionForm
      .get('purchaseOrderId')
      ?.valueChanges.subscribe((id: number) => {
        if (id) {
          this.purchaseService
            .getPurchaseOrderById(id)
            .subscribe((res: any) => {
              const order = res.result;
              const purchaseRequestId = order.purchaseRequestId;
              this.purchaseService
                .getPurchaseRequestById(purchaseRequestId)
                .subscribe((res: any) => {
                  const request = res.result;
                  console.log(request);
                  this.addPermissionForm.patchValue({
                    storeId: request.storeId,
                  });
                });
              console.log(order);

              this.addPermissionForm.patchValue({
                targetId: order.supplierId,
                notes: order.description || '',
              });
              this.items.clear();
              order.items.forEach((item: any) => {
                const group = this.fb.group({
                  itemId: [item.itemId, Validators.required],
                  quantity: [item.requestedQuantity || 1, Validators.required],
                  unitPrice: [item.unitPrice || 0, Validators.required],
                  totalPrice: [item.requestedQuantity * item.unitPrice],
                  notes: [''],
                  hasExpiryDate: [item.hasExpiryDate],
                  productionDate: [item.hasExpiryDate ? '' : null],
                  expiryDate: [item.hasExpiryDate ? '' : null],
                });
                this.items.push(group);
              });
            });
        }
      });
  }

  getStatusDotClass(permission: any): string {
    if (
      permission.type === 'SalesReturn' ||
      permission.type === 'Manufacturing' ||
      permission.type === 'StoreTransfer'
    ) {
      return 'bg-orange';
    }

    if (permission.isPaid) {
      return 'bg-success';
    }

    if (
      permission.paidAmount > 0 &&
      permission.paidAmount < permission.totalAmount
    ) {
      return 'bg-info';
    }

    return 'bg-danger';
  }

  getAdditionType(type: string) {
    switch (type) {
      case 'Supplier':
        return 'استلام من مورد';
      case 'StoreTransfer':
        return 'استلام من مخزن اخر';
      case 'InventoryIncrease':
        return 'زيادة جرد';
      case 'SalesReturn':
        return 'مرتجع مبيعات';
      default:
        return 'غير معروف';
    }
  }
  getAccountingGuidanceName(name: string) {
    switch (name) {
      case 'Stores':
        return 'المخازن';
      case 'Treasury':
        return 'الخزينة';
      case 'Banks':
        return 'البنوك';
      case 'Revenues':
        return 'الإيرادات';
      case 'Accrual':
        return 'الاستحقاق';
      case 'OpeningEntry':
        return 'قيد افتتاحي';
      case 'ClosingEntry':
        return 'قيد اقفال';
      default:
        return 'غير معروف';
    }
  }

  getItemName(id: number): string {
    const item = this.allItems?.find((i) => +i.id === +id);
    return item?.name || '---';
  }

  getSupplierName(id: number): string {
    const supplier = this.allSuppliers?.find((s) => +s.id === +id);
    return supplier?.name || '---';
  }

  getStoreName(id: number): string {
    const store = this.allStores?.find((s) => +s.id === +id);
    return store?.name || '---';
  }
  // pagination handlers
  goToPage(page: number) {
    this.currentPage = page;
    this.loadReciptPermissions();
  }

  search() {
    this.currentPage = 1;
    this.loadReciptPermissions();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadReciptPermissions();
  }
  //
  resetForm() {
    this.addPermissionForm.reset();
    this.addPermissionForm.get('receiptType')?.setValue('Supplier');
    this.isEditMode = false;
    const items = this.addPermissionForm.get('items') as FormArray;
    items.clear();
    this.addItemRow();
    this.currentReciptPermissionId = null;
  }
  checkFormErrors(formGroup: FormGroup | FormArray, path: string = '') {
    Object.keys(formGroup.controls).forEach((key) => {
      const control = formGroup.get(key);
      const controlPath = path ? `${path}.${key}` : key;

      if (control instanceof FormGroup || control instanceof FormArray) {
        this.checkFormErrors(control, controlPath);
      } else if (control && control.invalid) {
        console.warn(`Invalid field: ${controlPath}`, control.errors);
      }
    });
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterreciptPermissions = this.reciptPermissions.filter(
      (reciptPermission: any) => {
        let matches = true;

        if (filters['documentNumber']) {
          matches =
            matches &&
            reciptPermission.documentNumber === filters['documentNumber'];
        }
        if (filters['isPaid'] !== undefined && filters['isPaid'] !== '') {
          matches = matches && reciptPermission.isPaid === filters['isPaid'];
        }

        return matches;
      },
    );
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
  openReciptPermissionDetails(permission: any) {
    this.selectedReciptPermission = permission;
    const modal = new bootstrap.Modal(
      document.getElementById('reciptPermissionDetailsModal'),
    );
    modal.show();
  }
}
