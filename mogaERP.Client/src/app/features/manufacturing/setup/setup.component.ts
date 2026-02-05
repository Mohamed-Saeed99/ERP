import { group } from '@angular/animations';
import { Component } from '@angular/core';
import { MessageService } from 'primeng/api';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { ManufacturingService } from '../../../core/services/manufacturing.service';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
import { NgxStepperModule } from 'ngx-stepper';
import html2pdf from 'html2pdf.js';

declare var bootstrap: any;

@Component({
  selector: 'app-setup',
  templateUrl: './setup.component.html',
  styleUrl: './setup.component.css',
  providers: [MessageService],
})
export class SetupComponent {
  userName: string = '';
  role = sessionStorage.getItem('role') || '';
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
  currentProductId: number | null = null;
  isFilter: boolean = false;
  //
  products!: any;
  items!: any;
  units!: any;
  groups!: any;
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  addProductForm!: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private sysSettingsService: SysSettingsService,
    private manufacturingService: ManufacturingService,
    private toastService: MessageService,
  ) {
    this.addProductForm = this.fb.group({
      ProductName: ['', Validators.required],
      unitId: ['', Validators.required],
      groupId: ['', Validators.required],
      billOfMaterials: this.fb.array([this.createBomRow()]),
      operations: this.fb.array([this.createOperationRow(1)]),
    });
  }
  createBomRow(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      unitId: ['', Validators.required],
      quantity: [0, [Validators.required, Validators.min(0.01)]],
      lossPercentage: [0, [Validators.min(0), Validators.max(100)]],
      notes: [''],
    });
  }
  createOperationRow(sequence: number): FormGroup {
    return this.fb.group({
      operationName: [null, Validators.required],
      sequence: [sequence],
      expectedHours: [0.1, Validators.required],
    });
  }

  get billOfMaterials() {
    return this.addProductForm.get('billOfMaterials') as FormArray;
  }
  get operations() {
    return this.addProductForm.get('operations') as FormArray;
  }

  addBomRow() {
    this.billOfMaterials.push(this.createBomRow());
  }

  addOperationRow() {
    const nextSeq = this.operations.length + 1;
    this.operations.push(this.createOperationRow(nextSeq));
  }

  removeBomRow(index: number) {
    this.billOfMaterials.removeAt(index);
  }

  removeOperationRow(index: number) {
    this.operations.removeAt(index);

    this.operations.controls.forEach((ctrl, i) => {
      ctrl.get('sequence')?.setValue(i + 1);
    });
  }

  getOperationLabel(index: number): string {
    const n = index + 1;

    const units: string[] = [
      '',
      'الأولى',
      'الثانية',
      'الثالثة',
      'الرابعة',
      'الخامسة',
      'السادسة',
      'السابعة',
      'الثامنة',
      'التاسعة',
    ];

    const teens: string[] = [
      '',
      'الحادية عشرة',
      'الثانية عشرة',
      'الثالثة عشرة',
      'الرابعة عشرة',
      'الخامسة عشرة',
      'السادسة عشرة',
      'السابعة عشرة',
      'الثامنة عشرة',
      'التاسعة عشرة',
    ];

    const tens: string[] = [
      '',
      '',
      'العشرون',
      'الثلاثون',
      'الأربعون',
      'الخمسون',
      'الستون',
      'السبعون',
      'الثمانون',
      'التسعون',
    ];

    if (n < 10) {
      return `العملية ${units[n]}`;
    }

    if (n >= 10 && n < 20) {
      if (n === 10) return 'العملية العاشرة';
      return `العملية ${teens[n - 10]}`;
    }

    if (n < 100) {
      const u = n % 10;
      const t = Math.floor(n / 10);

      if (u === 0) {
        return `العملية ${tens[t]}`;
      }

      return `العملية ${units[u]} و${tens[t]}`;
    }

    return `العملية رقم ${n}`;
  }

  ngOnInit(): void {
    this.loadProducts();
    this.loadItems();
    this.loadUnits();
    this.loadGroups();
    this.userRole = sessionStorage.getItem('role');
  }
  // CRUD
  loadProducts() {
    this.manufacturingService
      .getAllProducts(this.currentPage, this.pageSize, this.searchTerm, true)
      .subscribe({
        next: (res) => {
          this.products = res.result.data;
          this.totalCount = res.result.totalCount;
          console.log('products', this.products);
        },
        error: (err) => {
          console.log(err);
        },
      });
  }
  trackByProduct(index: number, product: any) {
    return product.id;
  }
  loadItems() {
    this.sysSettingsService.getAllItems(1, 100, '', true).subscribe({
      next: (res) => {
        this.items = res.result.data.filter((item: any) => item.type === 'Raw');
        console.log('items', this.items);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  loadUnits() {
    this.sysSettingsService.getAllItemsUnits(1, 100, '', true).subscribe({
      next: (res) => {
        this.units = res.result;
        console.log('units', this.units);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  loadGroups() {
    this.sysSettingsService.getAllItemsGroups('').subscribe({
      next: (res) => {
        this.groups = res.result;
        console.log('groups', this.groups);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  addProduct() {
    if (this.addProductForm.invalid) {
      this.addProductForm.markAllAsTouched();
      return;
    }

    const formData = this.addProductForm.value;

    if (this.isEditMode && this.currentProductId !== null) {
      this.manufacturingService
        .updateProduct(this.currentProductId, formData)
        .subscribe({
          next: (res: any) => {
            this.loadProducts();
            this.addProductForm.reset();
            this.isEditMode = false;
            this.currentProductId = null;
            this.toastService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل المنتج بنجاح',
            });
            setTimeout(() => {
              const modalElement = document.getElementById('addProductModal');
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
      this.manufacturingService.addProduct(formData).subscribe({
        next: (res) => {
          console.log(res);
          console.log(this.addProductForm.value);

          this.loadProducts();
          this.addProductForm.reset();
          if (res.isSuccess == true) {
            this.toastService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة المنتج بنجاح',
            });
          } else {
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة المنتج',
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  Product!: any;
  editProduct(id: number) {
    const modalElement = document.getElementById('productDetailsModal')!;
    const modalInstance = bootstrap.Modal.getInstance(modalElement);
    modalInstance?.hide();
    this.isEditMode = true;
    this.currentProductId = id;

    this.manufacturingService.getProductById(id).subscribe({
      next: (data) => {
        this.Product = data.result;
        console.log(this.Product);

        this.addProductForm.patchValue({
          ProductName: this.Product.productName,
          unitId: this.Product.unitId,
          groupId: this.Product.groupId,
        });

        const bomArray = this.addProductForm.get(
          'billOfMaterials',
        ) as FormArray;
        bomArray.clear();

        if (this.Product.billOfMaterials?.length > 0) {
          this.Product.billOfMaterials.forEach((bom: any) => {
            bomArray.push(
              this.fb.group({
                itemId: [bom.itemId, Validators.required],
                quantity: [bom.quantity, Validators.required],
                unitId: [bom.unitId, Validators.required],
                lossPercentage: [bom.lossPercentage],
                notes: [bom.notes],
              }),
            );
          });
        } else {
          this.addBomRow();
        }

        const opArray = this.addProductForm.get('operations') as FormArray;
        opArray.clear();

        if (this.Product.operations?.length > 0) {
          this.Product.operations
            .sort((a: any, b: any) => a.sequence - b.sequence)
            .forEach((op: any, i: any) => {
              opArray.push(this.createOperationRow(i + 1));
              opArray.at(i).patchValue({
                operationName: op.operationName,
                expectedHours: op.expectedHours ?? 1,
              });
            });
        } else {
          this.addOperationRow();
        }

        const modal = new bootstrap.Modal(
          document.getElementById('addProductModal')!,
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المنتج:', err);
      },
    });
  }

  deleteProduct(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا المنتج؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.manufacturingService.deleteProduct(id).subscribe({
          next: (res: any) => {
            this.loadProducts();
            if (res.isSuccess == true) {
              this.toastService.add({
                severity: 'success',
                summary: 'تم الحذف بنجاح',
                detail: 'تم حذف المنتج بنجاح',
              });
            } else {
              this.toastService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: 'فشل حذف المنتج',
              });
            }
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
          },
        });
      }
    });
  }
  openProduct(product: any) {
    this.getProductById(product.id);
  }
  selectedProduct!: any;
  getProductById(id: number) {
    this.manufacturingService.getProductById(id).subscribe({
      next: (data) => {
        this.selectedProduct = data.result;
        console.log(this.selectedProduct);
        const modal = new bootstrap.Modal(
          document.getElementById('productDetailsModal')!,
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المنتج:', err);
      },
    });
  }
  generateProductPDFById(id: number) {}
  exportProductToPDF() {
    this.manufacturingService
      .getProductById(this.selectedProduct.id)
      .subscribe({
        next: (res) => {
          setTimeout(() => {
            const element = document.getElementById('printableProductDetails');
            if (!element) return;

            element.classList.remove('d-none');
            document.body.classList.add('print-mode');

            const options = {
              margin: 0.5,
              filename: `تفاصيل -${this.selectedProduct.productName}.pdf`,
              image: { type: 'jpeg' as const, quality: 0.98 },
              html2canvas: { scale: 2, useCORS: true },
              jsPDF: {
                unit: 'in',
                format: 'a4',
                orientation: 'portrait' as const,
              },
            };

            html2pdf()
              .set(options)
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
          }, 300);
        },
        error: (err) => {
          console.error('فشل تحميل بيانات إيصال التوريد:', err);
        },
      });
  }
  // Helpers
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadProducts();
  }
  search() {
    this.currentPage = 1;
    this.loadProducts();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadProducts();
  }
  resetForm() {
    this.addProductForm.reset();
    this.isEditMode = false;
    this.currentProductId = null;
    const bomArray = this.addProductForm.get('billOfMaterials') as FormArray;
    bomArray.clear();
    this.addBomRow();
    const opArray = this.addProductForm.get('operations') as FormArray;
    opArray.clear();
    this.addOperationRow();
  }
  getLossClass(loss: number | string): string {
    const val = Number(loss);
    if (isNaN(val)) return '';
    if (val < 2) return 'loss-normal';
    if (val < 4) return 'loss-low';
    if (val < 6) return 'loss-medium';
    if (val < 8) return 'loss-high';
    return 'loss-very-high';
  }
  onItemSelect(index: number) {
    const itemId = this.addProductForm
      .get('billOfMaterials')
      ?.get(index.toString())
      ?.get('itemId')?.value;

    this.sysSettingsService.getItemById(itemId).subscribe({
      next: (data: any) => {
        console.log(data);
        this.addProductForm
          .get('billOfMaterials')
          ?.get(index.toString())
          ?.get('unitId')
          ?.setValue(data.result.unitId);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المنتج:', err);
      },
    });
    console.log('item selected', itemId);
  }
  get operationSteps() {
    return (
      this.selectedProduct?.operations?.map((op: any) => ({
        label: `${op.operationName}`,
      })) || []
    );
  }
  // حساب إجمالي الساعات
  get totalExpectedHours(): number {
    if (!this.selectedProduct?.operations) return 0;

    return this.selectedProduct.operations.reduce(
      (total: number, operation: any) => {
        return total + (operation.expectedHours || 0);
      },
      0,
    );
  }

  // حساب متوسط مدة كل عملية
  get averageOperationHours(): number {
    if (
      !this.selectedProduct?.operations ||
      this.selectedProduct.operations.length === 0
    )
      return 0;

    const total = this.totalExpectedHours;
    return total / this.selectedProduct.operations.length;
  }

  // الحصول على عدد العمليات
  get operationsCount(): number {
    return this.selectedProduct?.operations?.length || 0;
  }

  // الحصول على أطول عملية
  get longestOperation(): any {
    if (!this.selectedProduct?.operations) return null;

    return this.selectedProduct.operations.reduce(
      (longest: any, current: any) => {
        return current.expectedHours > longest.expectedHours
          ? current
          : longest;
      },
    );
  }

  // الحصول على أقصر عملية
  get shortestOperation(): any {
    if (!this.selectedProduct?.operations) return null;

    return this.selectedProduct.operations.reduce(
      (shortest: any, current: any) => {
        return current.expectedHours < shortest.expectedHours
          ? current
          : shortest;
      },
    );
  }
}
