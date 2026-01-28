import { Component } from '@angular/core';
import { FormBuilder, FormGroup, FormArray, Validators } from '@angular/forms';
import { ManufacturingService } from '../../../core/services/manufacturing.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { MessageService } from 'primeng/api';
import { InventoryService } from '../../../core/services/inventory.service';
declare var bootstrap: any;
export enum ManufacturingOrderStatus {
  Draft = 'Draft',
  Planned = 'Planned',
  InProgress = 'InProgress',
  Paused = 'Paused',
  Completed = 'Completed',
  Cancelled = 'Cancelled',
}

@Component({
  selector: 'app-production-order',
  templateUrl: './production-order.component.html',
  styleUrl: './production-order.component.css',
  providers: [MessageService],
})
export class ProductionOrderComponent {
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
  currentOrderId: number | null = null;
  isFilter: boolean = false;
  productionStoreId!: number;
  //
  products!: any;
  productOrders!: any;
  itemList!: any;
  units!: any;
  productData!: any;
  // pagination state
  pageSize: number = 16;
  totalCount!: number;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  addProductOrderForm!: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private manufacturingService: ManufacturingService,
    private inventoryService: InventoryService,
    private sysSettingsService: SysSettingsService,
    private messageService: MessageService
  ) {
    this.addProductOrderForm = this.fb.group({
      productId: [null, Validators.required],
      requiredQuantity: [1, [Validators.required, Validators.min(1)]],
      plannedStartDate: ['', Validators.required],
      plannedEndDate: ['', Validators.required],
      isUrgent: [false],
      totalOperatingExpenses: [
        0,
        [Validators.required, Validators.min(1), Validators.max(100)],
      ],
      totalLaborCost: [
        0,
        [Validators.required, Validators.min(1), Validators.max(100)],
      ],
      productionStoreId: [this.productionStoreId, Validators.required],
      manufacturingOrderItems: this.fb.array([this.createItem()]),
    });
    this.addProductOrderForm
      .get('productId')
      ?.valueChanges.subscribe((value) => {
        if (!value) return;

        this.manufacturingService.getProductById(value).subscribe({
          next: (res) => {
            this.productData = res.result;
            console.log('product Data', this.productData);
            const bomItems = this.productData.billOfMaterials || [];
            const itemsArray = this.BOMItems;
            itemsArray.clear();
            bomItems.forEach((bom: any) => {
              itemsArray.push(
                this.fb.group({
                  itemId: [bom.itemId, Validators.required],
                  unitId: [bom.unitId, Validators.required],
                  quantityRequired: [bom.quantity, Validators.required],
                  lossPercentage: [bom.lossPercentage, Validators.required],
                  storeBalance: [0],
                })
              );
            });
            this.updateBOMQuantities();
            this.fetchStoreBalanceForBOM();
          },
          error: (err) => {
            console.log(err);
          },
        });
      });
    this.addProductOrderForm.get('requiredQuantity')?.valueChanges.subscribe(() => {
      this.updateBOMQuantities();
    });
  }
  updateBOMQuantities() {
    const qty = this.addProductOrderForm.get('requiredQuantity')?.value || 1;
    if (!this.productData?.billOfMaterials) return;
    this.BOMItems.controls.forEach((ctrl, index) => {
      const baseQty = this.productData.billOfMaterials[index]?.quantity || 0;
      const newQty = baseQty * qty;
      const fixedQty = parseFloat(newQty.toFixed(4));
      ctrl.get('quantityRequired')?.setValue(fixedQty, { emitEvent: false });
    });
  }
  fetchStoreBalanceForBOM() {
    if (!this.productionStoreId) return;

    this.BOMItems.controls.forEach((ctrl) => {
      const itemId = ctrl.get('itemId')?.value;

      this.manufacturingService
        .getItemStoreBalance(itemId, this.productionStoreId)
        .subscribe((res) => {
          if (res.isSuccess) {
            ctrl
              .get('storeBalance')
              ?.setValue(res.result.availableQuantity || 0);
            console.log('storeBalance', res.result.availableQuantity);
          } else console.log('storeBalance', res.message);
        });
    });
  }

  createItem(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      unitId: [null, Validators.required],
      quantityRequired: ['', Validators.required],
      lossPercentage: ['', Validators.required],
      storeBalance: [0],
    });
  }

  get BOMItems() {
    return this.addProductOrderForm.get('manufacturingOrderItems') as FormArray;
  }

  addItemsRow(): void {
    this.BOMItems.push(this.createItem());
  }

  removeItemsRow(index: number): void {
    if (this.BOMItems.length > 1) {
      this.BOMItems.removeAt(index);
    }
  }

  ngOnInit(): void {
    this.getProducts();
    this.loadProductOrders();
    this.getItems();
    this.getUnits();
    this.userRole = sessionStorage.getItem('role');
    this.sysSettingsService.getAllStores('').subscribe((res) => {
      const stores = res.result || [];

      const productionStore = stores.find(
        (s: any) =>
          s.name.replace(/\s/g, '').includes('الانتاج') ||
          s.name.replace(/\s/g, '').includes('الإنتاج')
      );

      if (productionStore) {
        this.productionStoreId = productionStore.id;
        this.addProductOrderForm
          .get('productionStoreId')
          ?.setValue(this.productionStoreId);
      }
    });
  }

  getProducts() {
    this.manufacturingService.getAllProducts(1, 10000, '', true).subscribe({
      next: (res) => {
        this.products = res.result.data;
        console.log('products', this.products);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  loadProductOrders() {
    this.manufacturingService
      .getAllProductOrders(
        this.currentPage,
        this.pageSize,
        this.searchTerm,
        true
      )
      .subscribe({
        next: (res) => {
          this.productOrders = res.result.data;
          this.totalCount = res.result.totalCount;
          console.log('productOrders', this.productOrders);
        },
        error: (err) => {
          console.log(err);
        },
      });
  }
  trackByProductOrder(index: number, order: any): number {
    return order.id;
  }

  getItems() {
    this.sysSettingsService.getAllItems(1, 10000, '', true).subscribe({
      next: (res) => {
        this.itemList = res.result.data;
        console.log('items', this.itemList);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  getUnits() {
    this.sysSettingsService.getAllItemsUnits(1, 10000, '', true).subscribe({
      next: (res) => {
        this.units = res.result;
        console.log('units', this.units);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  onExchangeRequest() {
    const disbursementItems = this.mapToDisbursementItems();

    if (disbursementItems.length === 0) {
      this.messageService.add({
        severity: 'info',
        summary: 'لا يوجد عجز يستدعي طلب صرف',
      });
      return;
    }

    const requestBody = {
      date: new Date().toISOString().substring(0, 10),
      type: 'StoreTransfer',
      targetId: this.productionStoreId,
      items: disbursementItems,
      notes: 'صرف خامات للتصنيع',
    };

    this.inventoryService.addExchangeRequest(requestBody).subscribe({
      next: (res) => {
        this.messageService.add({
          severity: 'success',
          summary: 'تم إنشاء طلب الصرف بنجاح',
        });
        console.log('Exchange Request created successfully', res);
        console.log('Request', requestBody);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  mapToDisbursementItems() {
    const itemsForm = this.addProductOrderForm.get(
      'manufacturingOrderItems'
    ) as FormArray;

    return itemsForm.controls
      .filter((ctrl) => ctrl.value.quantityRequired > ctrl.value.storeBalance)
      .map((ctrl) => ({
        itemId: ctrl.value.itemId,
        quantity: ctrl.value.quantityRequired - ctrl.value.storeBalance,
        unitId: ctrl.value.unitId,
      }));
  }

  addProductOrder() {
    if (this.addProductOrderForm.invalid) {
      this.addProductOrderForm.markAllAsTouched();
      this.checkFormErrors(this.addProductOrderForm);
      return;
    }

    const formData = this.addProductOrderForm.value;

    if (this.isEditMode && this.currentOrderId) {
      this.manufacturingService
        .updateProductOrder(this.currentOrderId, formData)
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
                  'addPurchaseRequestModal'
                );
                if (modalElement) {
                  const modalInstance =
                    bootstrap.Modal.getInstance(modalElement);
                  modalInstance?.hide();
                }
                this.resetForm();
              }, 1000);
              this.loadProductOrders();
              console.log(res);
              this.currentOrderId = null;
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
              detail: `${err.message}`,
            });
          },
        });
    } else {
      this.manufacturingService.addProductOrder(formData).subscribe({
        next: (res: any) => {
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            this.addProductOrderForm.get('purpose')?.setValue('');
            this.addProductOrderForm
              .get('requestDate')
              ?.setValue(new Date().toISOString().substring(0, 10));
            this.addProductOrderForm.get('storeId')?.setValue('');
            this.addProductOrderForm.get('notes')?.setValue('');
            this.addProductOrderForm.get('items')?.reset();
            console.log(res);
            this.loadProductOrders();
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
            console.log(res);
            console.log(formData);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: `${err.message}`,
          });
        },
      });
    }
  }
  request: any;
  editProductOrder(id: number) {
    this.isEditMode = true;
    this.currentOrderId = id;

    this.manufacturingService.getProductOrderById(id).subscribe({
      next: (res: any) => {
        this.request = res.result;
        console.log(this.request);
        this.BOMItems.clear();
        this.request.items.forEach((item: any) => {
          const itemGroup = this.createItem();
          itemGroup.patchValue({
            itemId: item.itemId,
            quantityRequired: item.quantity,
            notes: item.notes,
          });
          this.BOMItems.push(itemGroup);
        });
        this.addProductOrderForm.patchValue({
          requestDate: this.request.requestDate,
          purpose: this.request.purpose,
          storeId: this.request.storeId,
          notes: this.request.notes,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addProductOrderModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الشراء:', err);
      },
    });
  }
  deleteProductOrder(id: number) { }
  changeToNextStatus(order: any) {
    const nextStatus = this.getNextStatus(order.orderStatus);

    if (nextStatus === order.orderStatus) {
      return;
    }

    this.manufacturingService
      .updateStatus(order.id, nextStatus)
      .subscribe(() => {
        order.orderStatus = nextStatus;
      });
  }

  getNextStatus(current: ManufacturingOrderStatus): ManufacturingOrderStatus {
    switch (current) {
      case ManufacturingOrderStatus.Draft:
        return ManufacturingOrderStatus.Planned;

      case ManufacturingOrderStatus.Planned:
        return ManufacturingOrderStatus.InProgress;

      case ManufacturingOrderStatus.InProgress:
        return ManufacturingOrderStatus.Completed;

      case ManufacturingOrderStatus.Paused:
        return ManufacturingOrderStatus.InProgress;

      default:
        return current;
    }
  }
  getNextStatusLabel(current: ManufacturingOrderStatus): string {
    switch (current) {
      case ManufacturingOrderStatus.Draft:
        return 'بدء التخطيط';
      case ManufacturingOrderStatus.Planned:
        return 'بدء الإنتاج';
      case ManufacturingOrderStatus.InProgress:
        return 'إنهاء الأمر';
      case ManufacturingOrderStatus.Paused:
        return 'استئناف الإنتاج';
      default:
        return 'لا يوجد تغيير';
    }
  }

  generateProductPDFById(id: number) { }
  // Helpers
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadProductOrders();
  }
  search() {
    this.currentPage = 1;
    this.loadProductOrders();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadProductOrders();
  }
  resetForm() {
    this.addProductOrderForm.reset();
    this.isEditMode = false;
    this.currentOrderId = null;
    this.addProductOrderForm
      .get('productionStoreId')
      ?.setValue(this.productionStoreId);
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
  getStatusDotClass(status: string) {
    switch (status) {
      case 'Pending':
        return 'bg-warning';
      case 'InProgress':
        return 'bg-info';
      case 'Completed':
        return 'bg-success';
      default:
        return 'bg-secondary';
    }
  }
  getStatus(status: string): string {
    switch (status) {
      case 'Pending':
        return 'قيد الانتظار';
      case 'InProgress':
        return 'قيد التنفيذ';
      case 'Completed':
        return 'تم الإنجاز';
      case 'Paused':
        return 'تم التوقف';
      default:
        return 'غير معروف';
    }
  }
}
