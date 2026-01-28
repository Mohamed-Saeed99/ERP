import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { MessageService } from 'primeng/api';
import { Items } from '../../../core/models/system-settings/item';
import { MainGroups } from '../../../core/models/system-settings/maingroup';
import { ItemsUnits } from '../../../core/models/system-settings/itemUnits';
import { Store } from '../../../core/models/system-settings/stores';
import { PurchaseOrder } from '../../../core/models/purchase/purchase-order';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { PurchaseService } from '../../../core/services/purchase.service';
import { PurchaseRequest } from '../../../core/models/purchase/purchase-request';
import { Provider } from '../../../core/models/system-settings/providers';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { forkJoin } from 'rxjs';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
import { todayDateValidator } from '../../../core/validators/today-validator';
declare var bootstrap: any;
@Component({
  selector: 'app-purchase-order',
  templateUrl: './purchase-order.component.html',
  styleUrl: './purchase-order.component.css',
  providers: [MessageService],
})
export class PurchaseOrderComponent implements OnInit {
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
  currentPurchaseRequestId: number | null = null;
  isFilter: boolean = false;
  //
  purchaseOrders: PurchaseOrder[] = [];
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  get math() {
    return Math;
  }
  //
  stores: Store[] = [];
  allItems: Items[] = [];
  groups: MainGroups[] = [];
  units: ItemsUnits[] = [];
  purchaseRequests: PurchaseRequest[] = [];
  allSuppliers: Provider[] = [];
  //
  purchaseOrderForm: FormGroup;
  //
  purNumber!: string;
  purchaseDataForPrint!: any;
  //filter
  filterpurchaseOrders: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  selectedOrder: any = null;
  //
  userRole: string | null = null;

  constructor(
    private fb: FormBuilder,
    private purchaseService: PurchaseService,
    private messageService: MessageService,
    private sysService: SysSettingsService
  ) {
    this.purchaseOrderForm = this.fb.group({
      orderDate: [
        this.formatDateTimeLocal(new Date()),
        [Validators.required, todayDateValidator],
      ],
      purchaseRequestId: [null, Validators.required],
      supplierId: [null, Validators.required],
      description: [''],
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
    this.loadPurchaseOrders();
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
      unitId: [null, Validators.required],
      requestedQuantity: [0, [Validators.required, Validators.min(1)]],
      unitPrice: [0, [Validators.required, Validators.min(1)]],
      totalPrice: [0, [Validators.required, Validators.min(1)]],
    });
  }

  get items(): FormArray {
    return this.purchaseOrderForm.get('items') as FormArray;
  }

  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }
  //
  goToPage(page: number) {
    this.currentPage = page;
    this.loadPurchaseOrders();
  }

  search() {
    this.currentPage = 1;
    this.loadPurchaseOrders();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadPurchaseOrders();
  }
  trackByOrder(index: number, order: any): number {
    return order.id;
  }
  //
  loadPurchaseOrders() {
    this.purchaseService
      .getPurchaseOrders(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe((res) => {
        this.purchaseOrders = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log('Purchase Orders:', this.purchaseOrders);
        if (!this.filtersInitialized) {
          const supplierNames = Array.from(
            new Set(
              this.purchaseOrders
                .map((t: { supplierName: any }) => t?.supplierName)
                .filter(Boolean)
            )
          );
          const purchaseRequestNumbers = Array.from(
            new Set(
              this.purchaseOrders
                .map(
                  (t: { purchaseRequestNumber: any }) =>
                    t?.purchaseRequestNumber
                )
                .filter(Boolean)
            )
          );

          this.filtersConfig = [
            {
              key: 'supplierName',
              type: 'select',
              label: 'اسم المورد',
              options: supplierNames.map((s) => ({ name: s, value: s })),
            },
            {
              key: 'purchaseRequestNumber',
              type: 'select',
              label: 'رقم طلب الشراء',
              options: purchaseRequestNumbers.map((p) => ({
                name: p,
                value: p,
              })),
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
      items: this.sysService.getAllItems(1, 10000),
      groups: this.sysService.getAllMainGroups(),
      units: this.sysService.getAllItemsUnits(1, 10000),
      purchaseRequests: this.purchaseService.getPurchaseRequests(1, 10000),
      allSuppliers: this.sysService.getAllProviders(1, 10000),
    }).subscribe((res) => {
      this.allItems = res.items.result.data.filter(
        (i: any) => i.isDeleted === false
      );
      this.groups = res.groups.result.data;
      this.units = res.units.result.data;
      this.purchaseRequests = res.purchaseRequests.result.data.filter(
        (p: any) => p.isDeleted === false
      );
      this.allSuppliers = res.allSuppliers.result.data.filter(
        (s: any) => s.isDeleted === false
      );
      console.log('Items:', res.items);
      console.log('Groups:', res.groups);
      console.log('Units:', res.units);
      console.log('Purchase Requests:', res.purchaseRequests);
      console.log('Suppliers:', res.allSuppliers);
    });
  }
  addPurchaseOrder() {
    if (this.purchaseOrderForm.invalid) {
      this.purchaseOrderForm.markAllAsTouched();
      return;
    }

    const formData = this.purchaseOrderForm.value;

    if (this.isEditMode && this.currentPurchaseRequestId) {
      this.purchaseService
        .updatePurchaseOrder(this.currentPurchaseRequestId, formData)
        .subscribe({
          next: (res: any) => {
            if (res.isSuccess === true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              setTimeout(() => {
                const modalElement = document.getElementById(
                  'addPurchaseOrderModal'
                );
                if (modalElement) {
                  const modalInstance =
                    bootstrap.Modal.getInstance(modalElement);
                  modalInstance?.hide();
                }
                this.resetForm();
              }, 1000);
              this.loadPurchaseOrders();
              console.log(res);
              this.currentPurchaseRequestId = null;
              this.isEditMode = false;
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل التعديل',
                detail: `${res.message}`,
              });
            }
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل التعديل',
              detail: `فشل التعديل`,
            });
          },
        });
    } else {
      this.purchaseService.addPurchaseOrder(formData).subscribe({
        next: (res: any) => {
          if (res.isSuccess === true) {
            this.loadPurchaseOrders();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            this.resetForm();
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
          }
          this.purNumber = res.result.purchaseOrderNumber;
          this.purchaseDataForPrint = res.result;
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: `${err.result}`,
          });
        },
      });
    }
  }
  order!: any;
  editPurchaseOrder(id: number) {
    this.isEditMode = true;
    this.currentPurchaseRequestId = id;

    this.purchaseService.getPurchaseOrderById(id).subscribe({
      next: (data: any) => {
        this.order = data.result;
        console.log(this.order);
        const itemsArray = this.purchaseOrderForm.get('items') as FormArray;
        itemsArray.clear();
        this.order.items.forEach((item: any) => {
          itemsArray.push(
            this.fb.group({
              itemId: [item.itemId ?? item.id, Validators.required],
              requestedQuantity: [
                item.requestedQuantity ?? item.quantity,
                Validators.required,
              ],
              unitPrice: [item.unitPrice, Validators.required],
              totalPrice: [
                item.totalPrice ?? item.unitPrice * item.requestedQuantity,
                Validators.required,
              ],
            })
          );
        });
        this.purchaseOrderForm.patchValue({
          purchaseRequestId: this.order.purchaseRequestId,
          supplierId: this.order.supplierId,
          notes: this.order.notes,
          orderDate: this.order.orderDate,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addPurchaseorderModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الشراء:', err);
      },
    });
  }
  deletePurchaseOrder(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف طلب الشراء؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.purchaseService.deletePurchaseOrder(id).subscribe({
          next: () => {
            this.loadPurchaseOrders();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: 'تم حذف طلب الشراء بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل حذف أمر التوريد:', err);
            const serverMessage =
              err?.error?.result || 'حدث خطأ غير متوقع أثناء الحذف';
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: serverMessage,
            });
          },
        });
      }
    });
  }
  restorePurchaseOrder(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من استعادة أمر التوريد؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.purchaseService.deletePurchaseOrder(id).subscribe({
          next: () => {
            this.loadPurchaseOrders();
          },
          error: (err) => {
            console.error('فشل استعادة أمر التوريد:', err);
          },
        });
      }
    });
  }
  generatePurchaseOrderPDFById(id: number) {
    this.purchaseService.getPurchaseOrderById(id).subscribe({
      next: (res: any) => {
        this.purchaseDataForPrint = res.result;
        console.log(this.purchaseDataForPrint);
        setTimeout(() => {
          const element = document.getElementById('printablePurchaseOrder');
          if (!element) return;
          document.body.classList.add('print-mode');
          if (element) {
            const opt = {
              margin: 0,
              filename:
                'أمر_توريد_رقم_ ' +
                this.purchaseDataForPrint.orderNumber +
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
        console.error('فشل تحميل بيانات أمر التوريد:', err);
      },
    });
  }
  //
  resetForm() {
    this.purchaseOrderForm.reset();
    this.items.clear();
    this.addItemRow();
  }

  //
  setupQuotationSelectionListener() {
    this.purchaseOrderForm
      .get('purchaseRequestId')
      ?.valueChanges.subscribe((id: number) => {
        if (id) {
          this.purchaseService
            .getPurchaseRequestById(id)
            .subscribe((res: any) => {
              console.log(res);
              const price = res.result.priceQuotation;
              console.log(price);
              this.purchaseOrderForm.patchValue({
                supplierId: price.supplierId,
                description: price.notes,
              });

              this.items.clear();
              price.items.forEach((item: any) => {
                this.items.push(
                  this.fb.group({
                    itemId: [item.id || item.itemId],
                    requestedQuantity: [item.quantity],
                    unitPrice: [item.unitPrice],
                    totalPrice: [item.totalPrice],
                  })
                );
              });
            });
        }
      });
  }
  getTotalOrderPrice(): number {
    const total =
      this.purchaseDataForPrint?.items?.reduce(
        (acc: number, item: any) =>
          acc +
          (+item.totalPrice || +item.requestedQuantity * +item.unitPrice || 0),
        0
      ) || 0;
    return total;
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterpurchaseOrders = this.purchaseOrders.filter(
      (purchaseOrder: any) => {
        let matches = true;

        if (filters['supplierName']) {
          matches =
            matches && purchaseOrder.supplierName === filters['supplierName'];
        }
        if (filters['purchaseRequestNumber']) {
          matches =
            matches &&
            purchaseOrder.purchaseRequestNumber ===
            filters['purchaseRequestNumber'];
        }

        return matches;
      }
    );
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

  openOrderDetailsModal(order: any) {
    this.selectedOrder = order;
    const modalElement = document.getElementById('purchaseOrderDetailsModal');
    const modal = new bootstrap.Modal(modalElement);
    modal.show();
  }

}
