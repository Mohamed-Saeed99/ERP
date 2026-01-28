import { Component, EventEmitter, Output } from '@angular/core';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormGroup,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { MessageService } from 'primeng/api';
import { Customers } from '../../../core/models/system-settings/customers';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { SalesService } from '../../../core/services/sales.service';
import { forkJoin } from 'rxjs';
import Swal from 'sweetalert2';
import { Items } from '../../../core/models/system-settings/item';
declare var bootstrap: any;
import html2pdf from 'html2pdf.js';
import { Taxes } from '../../../core/models/system-settings/taxes';
import { todayDateValidator } from '../../../core/validators/today-validator';

@Component({
  selector: 'app-quotations',
  templateUrl: './quotations.component.html',
  styleUrl: './quotations.component.css',
  providers: [MessageService],
})
export class QuotationsComponent {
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
  currentQuotationId: number | null = null;
  isFilter: boolean = false;
  //
  quotations: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  customers: Customers[] = [];
  allItems: Items[] = [];
  allTaxes: Taxes[] = [];
  //
  quotationForm: FormGroup;
  //
  quotataionData: any;
  //filter
  filterquotations: any[] = [];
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
    this.quotationForm = this.fb.group({
      quotationDate: [
        this.formatDateTimeLocal(new Date()),
        [Validators.required, todayDateValidator],
      ],
      customerId: [null, Validators.required],
      validityPeriod: ['', Validators.required],
      isTaxIncluded: [false],
      taxId: [null],
      description: [''],
      items: this.fb.array([this.createItemGroup()]),
      paymentTerms: this.fb.array(
        [this.createPaymentTermGroup()],
        [this.validatePercentages.bind(this)]
      ),
    });
    this.quotationForm
      .get('isTaxIncluded')
      ?.valueChanges.subscribe((isIncluded: boolean) => {
        if (isIncluded) {
          const vat = this.allTaxes.find((t) => {
            const normalizedName = t.name
              ?.toLowerCase()
              .replace(/[ةه]/g, 'ه')
              .replace(/[أإآا]/g, 'ا')
              .replace(/\s+/g, '');

            return normalizedName?.includes('القيمهالمضافه');
          });

          this.quotationForm.get('taxId')?.setValue(vat?.id ?? null);
          console.log('vat', vat);
        } else {
          this.quotationForm.get('taxId')?.setValue(null);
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
      quantity: [1, [Validators.required, Validators.min(1)]],
      unitPrice: [0, [Validators.required, Validators.min(1)]],
      totalPrice: [{ value: 1 }],
    });
  }
  createPaymentTermGroup(): FormGroup {
    return this.fb.group({
      condition: ['', Validators.required],
      percentage: [
        0,
        [Validators.required, Validators.min(1), Validators.max(100)],
      ],
    });
  }
  get items(): FormArray {
    return this.quotationForm.get('items') as FormArray;
  }
  get paymentTerms(): FormArray {
    return this.quotationForm.get('paymentTerms') as FormArray;
  }
  addItemRow() {
    const group = this.createItemGroup();
    this.items.push(group);
    this.setupTotalCalculation(group);
  }
  addPaymentTermRow() {
    this.paymentTerms.push(this.createPaymentTermGroup());
  }
  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }
  removePaymentTermRow(index: number) {
    if (this.paymentTerms.length > 1) {
      this.paymentTerms.removeAt(index);
    }
  }
  //
  ngOnInit(): void {
    this.loadQuotations();
    this.loadInitialData();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }
  // CRUD
  loadQuotations() {
    this.salesService
      .getAllQuotations(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe((res) => {
        this.quotations = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log('Quotations:', this.quotations);
        if (!this.filtersInitialized) {
          const customerNames = Array.from(
            new Set(
              this.quotations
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
      customers: this.systemSettingsService.getCustomers(1, 100, '', true),
      items: this.systemSettingsService.getAllItems(1, 100, '', true),
      taxes: this.systemSettingsService.getTaxes(1, 100, '', true),
    }).subscribe(({ customers, items, taxes }) => {
      this.customers = customers.result.data.filter((i: any) => !i.isDeleted);
      this.allItems = items.result.data.filter((i: any) => !i.isDeleted);
      this.allTaxes = taxes.result.data;
      console.log('Customers:', this.customers);
      console.log('Items:', this.allItems);
      console.log('Taxes:', this.allTaxes);
    });
  }
  trackByQuotation(index: number, item: any): number {
    return item.id;
  }
  quotation: any | null = null;
  addQuotation() {
    if (this.quotationForm.invalid) {
      this.quotationForm.markAllAsTouched();
      return;
    }

    const formData = this.quotationForm.value;

    if (this.isEditMode && this.currentQuotationId) {
      this.salesService
        .updateQuotation(this.currentQuotationId, formData)
        .subscribe({
          next: (res: any) => {
            if (res.isSuccess === true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              // this.CloseModal();
              this.loadQuotations();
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
      this.salesService.addQuotation(formData).subscribe({
        next: (res: any) => {
          this.quotataionData = res.result;
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            // this.CloseModal();
            // this.quotationForm.reset();
            this.resetForm();
            console.log(res);
            this.loadQuotations();
            setTimeout(() => {
              const element = document.getElementById('printableQuotation');
              if (element) {
                const opt = {
                  margin: 0,
                  filename: `${this.quotataionData.quotationNumber}.pdf`,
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
            console.log(formData);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  editQuotation(id: number) {
    this.isEditMode = true;
    this.currentQuotationId = id;

    this.salesService.getQuotationById(id).subscribe({
      next: (res: any) => {
        this.quotation = res.result;
        console.log(this.quotation);

        this.quotationForm.patchValue({
          quotationDate: this.quotation.quotationDate,
          customerId: this.quotation.customerData.id,
          description: this.quotation.description,
          validityPeriod: this.quotation.validityPeriod,
          isTaxIncluded: this.quotation.isTaxIncluded,
          items: this.quotation.items,
          paymentTerms: this.quotation.paymentTerms,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addQuotationModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات عرض السعر:', err);
        console.error('فشل تحميل بيانات عرض السعر:', err);
      },
    });
  }
  deleteQuotation(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من حذف العرض؟',
      icon: 'warning',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.salesService.deleteQuotation(id).subscribe({
          next: () => {
            this.loadQuotations();
          },
          error: (err) => {
            console.error('فشل حذف العرض:', err);
            const serverMessage =
              err?.error?.message || 'حدث خطأ غير متوقع أثناء الحذف';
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
  restoreQuotation(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: 'هل أنت متأكد من استعادة العرض؟',
      icon: 'warning',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.salesService.deleteQuotation(id).subscribe({
          next: () => {
            this.loadQuotations();
          },
          error: (err) => {
            console.error('فشل حذف العرض:', err);
          },
        });
      }
    });
  }
  // Handlers
  generateQuotationPDFById(id: number) {
    this.salesService.getQuotationById(id).subscribe({
      next: (res: any) => {
        this.quotataionData = res.result;
        console.log(this.quotataionData);
        setTimeout(() => {
          const element = document.getElementById('printableQuotation');
          if (element) {
            const opt = {
              margin: 0,
              filename: `${this.quotataionData.quotationNumber}.pdf`,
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
        console.error('فشل تحميل بيانات عرض السعر:', err);
      },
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
  validatePercentages(control: AbstractControl): ValidationErrors | null {
    if (!(control instanceof FormArray)) return null;

    const percentages = control.controls.map((c) =>
      Number(c.get('percentage')?.value || 0)
    );
    const total = percentages.reduce((a, b) => a + b, 0);

    if (percentages.every((v) => v === 0)) return null;

    return total === 100 ? null : { invalidTotalPercentage: true };
  }

  resetForm() {
    this.quotationForm.reset();
    this.quotationForm
      .get('quotationDate')
      ?.setValue(new Date().toISOString().split('T')[0]);
    this.quotationForm.get('isTaxIncluded')?.setValue(false);
    this.isEditMode = false;
    this.currentQuotationId = null;
  }
  // Pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadQuotations();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadQuotations();
  }
  onItemChange(selectedItem: any, index: number) {
    console.log(selectedItem);
    this.items.at(index)?.get('unitPrice')?.setValue(selectedItem.price);
  }

  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterquotations = this.quotations.filter((quotation: any) => {
      let matches = true;

      if (filters['customerName']) {
        matches = matches && quotation.customerName === filters['customerName'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
