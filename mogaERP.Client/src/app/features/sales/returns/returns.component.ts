import { Component, EventEmitter, Output } from '@angular/core';
import { FormArray, FormGroup, Validators } from '@angular/forms';
import { Customers } from '../../../core/models/system-settings/customers';
import { Items } from '../../../core/models/system-settings/item';
import { Taxes } from '../../../core/models/system-settings/taxes';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { SalesService } from '../../../core/services/sales.service';
import { MessageService } from 'primeng/api';
import { FormBuilder } from '@angular/forms';
import { forkJoin } from 'rxjs';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
import { group } from '@angular/animations';
declare var bootstrap: any;
@Component({
  selector: 'app-returns',
  templateUrl: './returns.component.html',
  styleUrl: './returns.component.css',
  providers: [MessageService],
})
export class ReturnsComponent {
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
  currentReturnId: number | null = null;
  isFilter: boolean = false;
  //
  returns: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  customers: Customers[] = [];
  allInvoices: any[] = [];
  allItems: Items[] = [];
  allTaxes: Taxes[] = [];
  //
  returnForm!: FormGroup;
  //
  returnData: any;
  //filter
  filterreturns: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;

  constructor(
    private fb: FormBuilder,
    private systemSettingsService: SysSettingsService,
    private salesService: SalesService,
    private messageService: MessageService
  ) {
    this.returnForm = this.fb.group({
      returnDate: [
        this.formatDateTimeLocal(new Date()),
        Validators.required,
      ],
      customerId: [null, Validators.required],
      invoiceId: [null, Validators.required],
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

  createItemGroup(): FormGroup {
    return this.fb.group({
      isSelected: [false],
      itemId: [{ value: null, disabled: true }, Validators.required],
      originalQuantity: [{ value: 0, disabled: true }],
      quantity: [{ value: 0, disabled: true }, Validators.required],
      unitPrice: [{ value: 0, disabled: true }],
      withholdingTaxPercentage: [
        { value: 0, disabled: true },
        Validators.required,
      ],
      withholdingTaxId: [{ value: 0, disabled: true }, Validators.required],
      taxPercentage: [{ value: 0, disabled: true }, Validators.required],
      totalPrice: [{ value: 0, disabled: true }],
    });
  }

  get items(): FormArray {
    return this.returnForm.get('items') as FormArray;
  }
  addItemRow() {
    const group = this.createItemGroup();
    this.items.push(group);
    this.setupTotalCalculation(group);
  }
  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }
  ngOnInit(): void {
    this.loadReturns();
    this.loadInitialData();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }
  // CRUD
  loadReturns() {
    this.salesService
      .getAllReturns(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe((res) => {
        this.returns = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log('Returns:', this.returns);
        if (!this.filtersInitialized) {
          const customerNames = Array.from(
            new Set(
              this.returns
                .map((t: { customerName: any }) => t?.customerName)
                .filter(Boolean)
            )
          );
          this.filtersConfig = [
            {
              key: 'customerName',
              type: 'select',
              label: 'اسم العميل',
              options: customerNames.map((s) => ({ name: s, value: s })),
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
  loadInitialData() {
    forkJoin({
      customers: this.systemSettingsService.getCustomers(1, 10000, ''),
      items: this.systemSettingsService.getAllItems(1, 10000, ''),
      taxes: this.systemSettingsService.getTaxes(1, 10000, ''),
      invoices: this.salesService.getAllInvoices(1, 10000, ''),
    }).subscribe((res) => {
      this.customers = res.customers.result.data.filter(
        (c: any) => !c.isDeleted
      );
      this.allItems = res.items.result.data.filter((c: any) => !c.isDeleted);
      this.allTaxes = res.taxes.result.data.filter((c: any) => !c.isDeleted);
      this.allInvoices = res.invoices.result.data.filter(
        (i: any) => i.isDeleted === false
      );
      console.log('Customers:', this.customers);
      console.log('Items:', this.allItems);
      console.log('Taxes:', this.allTaxes);
      console.log('Invoices:', this.allInvoices);
    });
  }
  trackByReturn(index: number, item: any) {
    return item.id;
  }
  return: any | null = null;
  addReturn() {
    if (this.returnForm.invalid) {
      this.returnForm.markAllAsTouched();
      return;
    }
    const formData = { ...this.returnForm.getRawValue() };
    formData.items = this.items
      .getRawValue()
      .filter((item: any) => item.isSelected)
      .map((item: any) => ({
        itemId: item.itemId,
        quantity: item.quantity,
        unitPrice: item.unitPrice,
        totalPrice: item.totalPrice,
        withholdingTaxPercentage: item.withholdingTaxPercentage,
        withholdingTaxId: item.withholdingTaxId,
        taxPercentage: item.taxPercentage,
      }));

    if (formData.items.length === 0) {
      this.messageService.add({
        severity: 'warn',
        summary: 'تحذير',
        detail: 'من فضلك اختر صنف واحد على الأقل للإرجاع',
      });
      return;
    }
    console.log(formData);

    if (this.isEditMode && this.currentReturnId) {
      this.salesService.updateReturn(this.currentReturnId, formData).subscribe({
        next: (res: any) => {
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل',
              detail: `${res.message}`,
            });
            this.loadReturns();
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل التعديل',
              detail: `${res.message}`,
            });
          }
        },
        error: (err) => console.error('فشل التعديل:', err),
      });
    } else {
      this.salesService.addReturn(formData).subscribe({
        next: (res: any) => {
          this.returnData = res.result;
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });

            this.returnForm.reset();
            this.loadReturns();

            setTimeout(() => {
              const element = document.getElementById('printableReturn');
              if (element) {
                const opt = {
                  margin: 0,
                  filename: `${this.returnData.returnNumber}.pdf`,
                  image: { type: 'jpeg' as const, quality: 0.98 },
                  html2canvas: { scale: 2 },
                  jsPDF: {
                    unit: 'in',
                    format: 'a4',
                    orientation: 'portrait' as const,
                  },
                };
                html2pdf().set(opt).from(element).save();
              }
            }, 500);
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
            console.log(res);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          console.log(formData);
        },
      });
    }
    console.log(this.returnForm.value);
  }
  invoiceData!: any;
  editReturn(id: number) {
    this.isEditMode = true;
    this.currentReturnId = id;

    this.salesService.getReturnById(id).subscribe({
      next: (res: any) => {
        this.return = res.result;
        console.log('Return Data:', this.return);


        this.returnForm.patchValue({
          returnDate: this.return.returnDate,
          customerId: this.return.customerId,
          invoiceId: this.return.invoiceId,
          description: this.return.description,
        });

        const invoiceId = this.return.invoiceId;
        this.salesService.getInvoiceById(invoiceId).subscribe({
          next: (res: any) => {
            this.invoiceData = res.result;
            console.log('Invoice Data:', this.invoiceData);

            const itemsFormArray = this.returnForm.get('items') as FormArray;
            itemsFormArray.clear();

            this.return.items.forEach((item: any) => {
              const invoiceItem = this.invoiceData.items.find(
                (invItem: any) => invItem.itemId === item.itemId
              );

              const originalQty = invoiceItem ? invoiceItem.quantity : 0;

              const itemGroup = this.fb.group({
                isSelected: [true],
                itemId: [
                  { value: item.itemId, disabled: true },
                  Validators.required,
                ],
                originalQuantity: [{ value: originalQty, disabled: true }],
                quantity: [
                  { value: item.quantity, disabled: false },
                  Validators.required,
                ],
                unitPrice: [{ value: item.unitPrice, disabled: true }],
                withholdingTaxId: [
                  { value: item.withholdingTaxId, disabled: true },
                  Validators.required,
                ],
                withholdingTaxPercentage: [
                  { value: item.withholdingTaxPercentage, disabled: true },
                  Validators.required,
                ],
                taxPercentage: [
                  { value: item.taxPercentage, disabled: true },
                  Validators.required,
                ],
                totalPrice: [{ value: item.totalBeforeTax, disabled: true }],
              });

              itemsFormArray.push(itemGroup);
            });

            const modal = new bootstrap.Modal(
              document.getElementById('addReturnModal')!
            );
            modal.show();
          },
          error: (err) => {
            console.error('Failed to load invoice data:', err);
          },
        });
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المرتجع:', err);
      },
    });
  }

  deleteReturn(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف هذا البيان',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.salesService.deleteReturn(id).subscribe({
          next: () => {
            this.loadReturns();
          },
          error: (err) => {
            console.error('فشل حذف البيان:', err);
          },
        });
      }
    });
  }
  restoreReturn(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من استعادة هذا البيان',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.salesService.deleteReturn(id).subscribe({
          next: () => {
            this.loadReturns();
          },
          error: (err) => {
            console.error('فشل استعادة البيان:', err);
          },
        });
      }
    });
  }
  // Pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadReturns();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadReturns();
  }
  // Helpers
  onInvoiceChange(invoiceId: number) {
    if (!invoiceId) return;
    console.log(invoiceId);
    this.salesService.getInvoiceById(invoiceId).subscribe((res: any) => {
      if (res.isSuccess) {
        const q = res.result;
        console.log(q);
        this.returnForm.patchValue({
          customerId: q.customerData.id,
          description: q.description,
        });
        const itemsFormArray = this.fb.array<FormGroup>([]);
        q.items.forEach((it: any) => {
          const group = this.createItemGroup();
          group.patchValue({
            itemId: it.itemId,
            originalQuantity: it.quantity,
            unitPrice: it.unitPrice,
            totalPrice: it.quantity * it.unitPrice,
            withholdingTaxPercentage:
              it.withholdingTaxPercentage ?? q.withholdingTaxPercentage ?? 0,
            withholdingTaxId: it.withholdingTaxId ?? q.withholdingTaxId ?? 0,
            taxPercentage: it.taxPercentage ?? q.taxPercentage ?? 0,
          });
          console.log('Items Data: ', group.value);
          console.log('Items Data: ', group);
          itemsFormArray.push(group);
        });
        this.returnForm.setControl('items', itemsFormArray);
      }
    });
  }
  onItemSelectionChange(index: number) {
    const itemGroup = this.items.at(index) as FormGroup;
    const isSelected = itemGroup.get('isSelected')?.value;
    const unitPrice = itemGroup.get('unitPrice')?.value || 0;
    const originalQty = itemGroup.get('originalQuantity')?.value || 0;
    if (isSelected) {
      itemGroup.get('quantity')?.enable({ emitEvent: false });
      itemGroup.get('quantity')?.setValue(originalQty, { emitEvent: true });
      const total = originalQty * unitPrice;
      itemGroup.get('totalPrice')?.setValue(total, { emitEvent: false });
    } else {
      itemGroup.get('quantity')?.setValue(0, { emitEvent: true });
      itemGroup.get('quantity')?.disable({ emitEvent: false });
      itemGroup.get('totalPrice')?.setValue(0, { emitEvent: false });
    }
  }

  onReturnQuantityChange(index: number) {
    const group = this.items.at(index) as FormGroup;
    const originalQuantity = group.get('originalQuantity')?.value || 0;
    const quantity = group.get('quantity')?.value || 0;
    const unitPrice = group.get('unitPrice')?.value || 0;
    if (quantity > originalQuantity) {
      group.get('quantity')?.setErrors({ greaterThanOriginal: true });
      group.get('totalPrice')?.setValue(0, { emitEvent: false });
    } else {
      group.get('quantity')?.setErrors(null);
      group
        .get('totalPrice')
        ?.setValue(quantity * unitPrice, { emitEvent: false });
    }
  }

  validatequantity(group: FormGroup) {
    const original = group.get('originalQuantity')?.value;
    const returned = group.get('quantity')?.value;

    if (returned > original) {
      group.get('quantity')?.setErrors({ greaterThanOriginal: true });
    } else {
      const control = group.get('quantity');
      if (control?.hasError('greaterThanOriginal')) {
        const newErrors = { ...control.errors };
        delete newErrors['greaterThanOriginal'];
        control.setErrors(Object.keys(newErrors).length ? newErrors : null);
      }
    }
  }

  generateReturnPDFById(id: number) {
    this.salesService.getReturnById(id).subscribe({
      next: (res: any) => {
        this.returnData = res.result;
        console.log(this.returnData);
        setTimeout(() => {
          const element = document.getElementById('printableReturn');
          if (element) {
            const opt = {
              margin: 0,
              filename: `${this.returnData.returnNumber}.pdf`,
              image: { type: 'jpeg' as const, quality: 0.98 },
              html2canvas: { scale: 2 },
              jsPDF: {
                unit: 'in',
                format: 'a4',
                orientation: 'portrait' as const,
              },
            };
            html2pdf().set(opt).from(element).save();
          }
        }, 500);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات عرض المرتجع:', err);
      },
    });
  }
  setupTotalCalculation(group: FormGroup) {
    group.get('quantity')?.valueChanges.subscribe(() => {
      this.updateTotal(group);
    });
    group.get('unitPrice')?.valueChanges.subscribe(() => {
      this.updateTotal(group);
    });
  }
  updateTotal(group: FormGroup) {
    const qty = group.get('quantity')?.value || 0;
    const price = group.get('unitPrice')?.value || 0;
    group.get('totalPrice')?.setValue(qty * price, { emitEvent: false });
  }
  resetForm() {
    this.returnForm.reset();
    this.addItemRow();
  }

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterreturns = this.returns.filter((r: any) => {
      let matches = true;

      if (filters['customerName']) {
        matches = matches && r.customerName === filters['customerName'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
