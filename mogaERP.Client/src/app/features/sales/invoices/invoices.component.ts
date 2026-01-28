import { Component, EventEmitter, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { Customers } from '../../../core/models/system-settings/customers';
import { Items } from '../../../core/models/system-settings/item';
import { SalesService } from '../../../core/services/sales.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { Taxes } from '../../../core/models/system-settings/taxes';
import { SettingsService } from '../../../core/services/settings.service';
import { forkJoin } from 'rxjs';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
import { FinanceService } from '../../../core/services/finance.service';
import { todayDateValidator } from '../../../core/validators/today-validator';
declare var bootstrap: any;
@Component({
  selector: 'app-invoices',
  templateUrl: './invoices.component.html',
  styleUrl: './invoices.component.css',
  providers: [MessageService],
})
export class InvoicesComponent {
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
  currentInvoiceId: number | null = null;
  isFilter: boolean = false;
  //
  invoices: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  allCustomers: Customers[] = [];
  allItems: Items[] = [];
  allTaxes: Taxes[] = [];
  allRevenueTypes: any[] = [];
  allQuotations: any[] = [];
  allStores: any[] = [];
  //
  invoiceForm: FormGroup;
  //
  invoiceData: any;
  //filter
  filterinvoices: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  vatTaxId: number | null = null;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private systemSettingsService: SysSettingsService,
    private salesService: SalesService,
    private messageService: MessageService,
    private financeService: FinanceService
  ) {
    this.invoiceForm = this.fb.group({
      hasQuotation: [true, Validators.required],
      invoiceDate: [
        this.formatDateTimeLocal(new Date()),
        [Validators.required, todayDateValidator],
      ],
      quotationId: [null],
      customerId: [null, Validators.required],
      storeId: [null, Validators.required],
      revenueTypeId: [null, Validators.required],
      isTaxIncluded: [true],
      taxId: [null],
      hasDiscount: [false],
      discount: [0],
      description: [''],
      items: this.fb.array([this.createItemGroup()]),
    });
    this.invoiceForm.get('hasQuotation')?.valueChanges.subscribe((val) => {
      const quotationControl = this.invoiceForm.get('quotationId');
      if (val === true) {
        quotationControl?.enable();
      } else {
        quotationControl?.disable();
        quotationControl?.reset();
      }
    });

    this.invoiceForm
      .get('isTaxIncluded')
      ?.valueChanges.subscribe((isIncluded: boolean) => {
        const taxIdControl = this.invoiceForm.get('taxId');
        if (isIncluded) {
          taxIdControl?.setValue(this.vatTaxId);
        } else {
          taxIdControl?.setValue(this.vatTaxId);
        }
      });

    this.items.controls.forEach((control) => {
      const group = control as FormGroup;
      this.setupTotalCalculation(group);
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
  //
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
  //
  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      quantity: [0, [Validators.required, Validators.min(1)]],
      unitPrice: [0, [Validators.required, Validators.min(1)]],
      totalPrice: [{ value: 0 }],
      withholdingTaxId: [null, Validators.required],
    });
  }
  get items(): FormArray {
    return this.invoiceForm.get('items') as FormArray;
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
    this.loadVatTax();
    this.loadInvoices();
    this.loadFormData();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }
  loadInvoices() {
    this.salesService
      .getAllInvoices(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe((res) => {
        this.invoices = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log('Invoices', this.invoices);
        if (!this.filtersInitialized) {
          const customerNames = Array.from(
            new Set(
              this.invoices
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
  loadFormData() {
    forkJoin({
      quotations: this.salesService.getAllQuotations(1, 100, '', true),
      customers: this.systemSettingsService.getCustomers(1, 100, '', true),
      items: this.systemSettingsService.getAllItems(1, 100, '', true),
      taxes: this.systemSettingsService.getTaxes(1, 100, '', true),
      revenueTypes: this.financeService.getAllAccounts(),
      stores: this.systemSettingsService.getAllStores(''),
    }).subscribe((res: any) => {
      this.allQuotations = res.quotations.result.data.filter(
        (q: any) => q.isDeleted == false
      );
      this.allCustomers = res.customers.result.data.filter(
        (c: any) => !c.isDeleted
      );
      this.allItems = res.items.result.data.filter((c: any) => !c.isDeleted);
      this.allTaxes = res.taxes.result.data.filter(
        (t: any) => t.id !== this.vatTaxId
      );
      this.allRevenueTypes = res.revenueTypes.result.filter(
        (a: any) => a.parentAccountName == 'الإيرادات'
      );
      this.allStores = res.stores.result.filter((c: any) => !c.isDeleted);
      console.log('Quotations', this.allQuotations);
      console.log('Customers', this.allCustomers);
      console.log('Items', this.allItems);
      console.log('Taxes', this.allTaxes);
      console.log('Revenue Types', this.allRevenueTypes);
      console.log('Stores', this.allStores);
    });
  }
  trackByInvoice(index: number, invoice: any): number {
    return invoice.id;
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
  addInvoice() {
    if (this.invoiceForm.invalid) {
      this.invoiceForm.markAllAsTouched();
      this.checkFormErrors(this.invoiceForm);
      return;
    }

    const formData = {
      ...this.invoiceForm.value,
      customerId: Number(this.invoiceForm.value.customerId),
      revenueTypeId: Number(this.invoiceForm.value.revenueTypeId),
      taxId: this.vatTaxId,
      discount: Number(
        this.invoiceForm.value.hasDiscount ? this.invoiceForm.value.discount : 0
      ),
      items: this.invoiceForm.value.items.map((i: any) => ({
        itemId: Number(i.itemId),
        quantity: Number(i.quantity),
        unitPrice: Number(i.unitPrice),
        withholdingTaxId: i.withholdingTaxId
          ? Number(i.withholdingTaxId)
          : null,
      })),
    };
    console.log(formData);
    if (this.isEditMode && this.currentInvoiceId) {
      this.salesService
        .updateInvoice(this.currentInvoiceId, formData)
        .subscribe({
          next: (res: any) => {
            if (res.isSuccess === true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              // this.CloseModal();
              this.loadInvoices();
              console.log(res);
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
          },
        });
    } else {
      this.salesService.addInvoice(formData).subscribe({
        next: (res: any) => {
          this.invoiceData = res.result;
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            // this.CloseModal();
            this.invoiceForm.reset();
            this.invoiceForm.get('isTaxIncluded')?.setValue(true);
            console.log(res);
            this.loadInvoices();
            setTimeout(() => {
              const element = document.getElementById('printableInvoice');
              if (element) {
                const opt = {
                  margin: 0,
                  filename: `${this.invoiceData.invoiceNumber}.pdf`,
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
            console.log('Values', this.invoiceForm.value);
            console.log(formData);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
            console.log(res);
          }
        },
        error: (err) => {
          const error = err.error;
          console.error('فشل الإضافة:', error);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: `${error.message}`,
          });
          console.log('Values', this.invoiceForm.value);
        },
      });
    }
  }
  invoice: any | null = null;
  editInvoice(id: number) {
    this.isEditMode = true;
    this.currentInvoiceId = id;

    this.salesService.getInvoiceById(id).subscribe({
      next: (res: any) => {
        this.invoice = res.result;
        console.log(this.invoice);
        this.invoiceForm.patchValue({
          invoiceDate: this.invoice.invoiceDate,
          customerId: this.invoice.customerId,
          storeId: this.invoice.storeId,
          quotationId: this.invoice.quotationId,
          revenueTypeId: this.invoice.revenueTypeId,
          description: this.invoice.description,
          validityPeriod: this.invoice.validityPeriod,
          isTaxIncluded: this.invoice.isTaxIncluded,
          items: this.invoice.items,
          paymentTerms: this.invoice.paymentTerms,
        });
        const itemsFormArray = this.invoiceForm.get('items') as FormArray;
        itemsFormArray.clear();

        this.invoice.items.forEach((item: any) => {
          const itemGroup = this.fb.group({
            itemId: [item.itemId, Validators.required],
            quantity: [item.quantity, [Validators.required, Validators.min(1)]],
            unitPrice: [
              item.unitPrice,
              [Validators.required, Validators.min(1)],
            ],
            totalPrice: [item.quantity * item.unitPrice],
            withholdingTaxId: [item.withholdingTaxId, Validators.required],
          });
          itemsFormArray.push(itemGroup);
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addInvoiceModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات عرض السعر:', err);
      },
    });
  }
  deleteInvoice(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف الفاتورة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.salesService.deleteInvoice(id).subscribe({
          next: () => {
            this.loadInvoices();
          },
          error: (err) => {
            console.error('فشل حذف الفاتورة:', err);
          },
        });
      }
    });
  }
  restoreInvocie(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من استعادة الفاتورة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.salesService.deleteInvoice(id).subscribe({
          next: () => {
            this.loadInvoices();
          },
          error: (err) => {
            console.error('فشل حذف الفاتورة:', err);
          },
        });
      }
    });
  }
  generateInvoicePDFById(id: number) {
    this.salesService.getInvoiceById(id).subscribe({
      next: (res: any) => {
        this.invoiceData = res.result;
        console.log(this.invoiceData);
        setTimeout(() => {
          const element = document.getElementById('printableInvoice');
          if (element) {
            const opt = {
              margin: 0,
              filename: `${this.invoiceData.invoiceNumber}.pdf`,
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
        console.error('فشل تحميل بيانات عرض السعر:', err);
      },
    });
  }
  // Pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadInvoices();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadInvoices();
  }
  // Handlers
  onQuotationChange(quotationId: number) {
    if (!quotationId) return;
    console.log(quotationId);
    this.salesService.getQuotationById(quotationId).subscribe((res: any) => {
      if (res.isSuccess) {
        const q = res.result;
        console.log(q);

        this.invoiceForm.patchValue({
          customerId: q.customerData.id,
          description: q.description,
          isTaxIncluded: q.isTaxIncluded,
        });

        const itemsFormArray = this.fb.array<FormGroup>([]);
        q.items.forEach((it: any) => {
          const group = this.createItemGroup();
          group.patchValue({
            itemId: it.itemId,
            quantity: it.quantity,
            unitPrice: it.unitPrice,
            totalPrice: it.quantity * it.unitPrice,
          });
          itemsFormArray.push(group);
        });
        this.invoiceForm.setControl('items', itemsFormArray);
      }
    });
  }

  getSelectedItemIds(): any[] {
    return this.items.controls
      .map((g) => g.get('itemId')?.value)
      .filter((v) => v !== null && v !== undefined && v !== '');
  }
  getAvailableItems(rowIndex: number) {
    const selected = this.getSelectedItemIds().map((v) => String(v));
    const currentValue = String(
      this.items.at(rowIndex).get('itemId')?.value ?? ''
    );
    return this.allItems.filter((it) => {
      const idStr = String(it.id);
      return idStr === currentValue || !selected.includes(idStr);
    });
  }
  resetForm() {
    this.invoiceForm.reset();
    this.invoiceForm.get('hasQuotation')?.setValue(true);
    this.invoiceForm.get('hasDiscount')?.setValue(false);
    this.invoiceForm
      .get('invoiceDate')
      ?.setValue(new Date().toISOString().split('T')[0]);
    this.items.clear();
    this.addItemRow();
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterinvoices = this.invoices.filter((invoice: any) => {
      let matches = true;

      if (filters['customerName']) {
        matches = matches && invoice.customerName === filters['customerName'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
  loadVatTax() {
    this.systemSettingsService.getTaxes(1, 100, '', true).subscribe({
      next: (res: any) => {
        const allTaxes = res.result.data || [];
        const vat = allTaxes.find((t: any) => {
          const normalized = this.normalizeText(t.name);
          return (
            normalized.includes('قيمه مضافه') ||
            normalized.includes('القيمه المضافه') ||
            normalized.includes('value added') ||
            normalized.includes('vat')
          );
        });

        if (vat) {
          this.vatTaxId = vat.id;
          console.log('تم تحديد ضريبة القيمة المضافة:', vat.name);
        } else {
          console.warn('لم يتم العثور على ضريبة القيمة المضافة');
        }
      },
    });
  }

  normalizeText(text: string): string {
    if (!text) return '';
    return text
      .trim()
      .replace(/\s+/g, ' ') // مسافات زيادة
      .replace(/[ةه]/g, 'ه') // توحيد الهاء والتاء المربوطة
      .replace(/[أإآا]/g, 'ا') // توحيد الألف
      .replace(/[ىي]/g, 'ي') // توحيد الياء
      .replace(/[^\u0621-\u064A\s]/g, '') // إزالة الرموز والنقط
      .replace('ضريبه', '') // إزالة كلمة "ضريبة"
      .toLowerCase();
  }
  getInvoiceStatusLabel(status: string): string {
    switch (status) {
      case 'Pending':
        return 'قيد الانتظار';
      case 'PartiallyPaid':
        return 'مدفوعة جزئيًا';
      case 'Paid':
        return 'مدفوعة بالكامل';
      case 'Cancelled':
        return 'ملغاة';
      default:
        return status;
    }
  }
  getStatusDotClass(status: string): string {
    switch (status) {
      case 'Paid':
        return 'bg-success';
      case 'PartiallyPaid':
        return 'bg-info';
      case 'Pending':
        return 'bg-warning';
      case 'Cancelled':
        return 'bg-danger';
      default:
        return 'bg-secondary';
    }
  }
}
