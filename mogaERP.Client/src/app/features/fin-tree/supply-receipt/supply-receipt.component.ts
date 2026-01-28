import { Component, ElementRef, ViewChild } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { FinanceService } from '../../../core/services/finance.service';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
import { MessageService } from 'primeng/api';
import { SalesService } from '../../../core/services/sales.service';
import { todayDateValidator } from '../../../core/validators/today-validator';
declare var bootstrap: any;
@Component({
  selector: 'app-supply-receipt',
  templateUrl: './supply-receipt.component.html',
  styleUrl: './supply-receipt.component.css',
  providers: [MessageService],
})
export class SupplyReceiptComponent {
  @ViewChild('printSection') printSection!: ElementRef;
  userName: string = sessionStorage.getItem('fullName')!;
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
  currentSupplyReceiptId: number | null = null;
  isFilter: boolean = false;
  //
  receiptNumber!: number;
  receiptData!: any;
  amountInWords!: string;
  //
  receipts!: any;
  treasuries!: any;
  accounts!: any;
  costCenters!: any;
  invoices!: any;
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  addSupplyReceiptForm!: FormGroup;
  printedSupplyReceipt!: any;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private finTreeService: FinanceService,
    private salesService: SalesService,
    private messageService: MessageService
  ) {
    this.addSupplyReceiptForm = this.fb.group({
      date: [this.formatDateTimeLocal(new Date()), [Validators.required]],
      treasuryId: [null, Validators.required],
      receivedFrom: ['', Validators.required],
      accountId: [null, Validators.required],
      amount: [
        '',
        [
          Validators.required,
          Validators.pattern('^[0-9]*$'),
          Validators.min(1),
        ],
      ],
      hasInvoice: [false],
      invoiceId: [{ value: null, disabled: true }],
      paymentType: ['Cash', Validators.required],
      costCenterId: [null, Validators.required],
      description: [''],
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
  ngOnInit() {
    this.loadSupplyReceipts();
    this.getTreasury();
    this.getInvoices();
    this.getCostCenters();
    this.getAccounts();
    this.userRole = sessionStorage.getItem('role');
    this.addSupplyReceiptForm
      .get('hasInvoice')
      ?.valueChanges.subscribe((checked) => {
        const invoiceControl = this.addSupplyReceiptForm.get('invoiceId');
        if (checked) {
          invoiceControl?.enable();
          invoiceControl?.setValidators([Validators.required]);
        } else {
          invoiceControl?.disable();
          invoiceControl?.reset();
          invoiceControl?.clearValidators();
          this.invoiceData = null;
        }
        invoiceControl?.updateValueAndValidity();
      });
  }
  loadSupplyReceipts() {
    this.finTreeService
      .getSupplyReceipts(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe({
        next: (response: any) => {
          this.receipts = response.result.data;
          this.totalCount = response.result.totalCount;
          console.log('Receipts : ', this.receipts);
        },
        error: (error) => {
          console.log(error);
        },
      });
  }
  trackByReceipt(id: number, index: number) {
    return id;
  }
  getTreasury() {
    this.finTreeService
      .getTreasuries(1, 100, '', true)
      .subscribe((res: any) => {
        this.treasuries = res.result.data;
        console.log('Treasuries : ', this.treasuries);
      });
  }
  getCostCenters() {
    this.finTreeService.GetCostCenterTreeHierarchicalData('').subscribe({
      next: (res: any) => {
        this.costCenters = this.extractLeafCostCenter(res.result);
        // this.costCenters = res;
        console.log('Filterated Cost Centers:', this.costCenters);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
  }
  getAccounts() {
    this.finTreeService.GetAccountTreeHierarchicalData('').subscribe({
      next: (res: any) => {
        this.accounts = this.extractLeafAccounts(res.result);
        console.log('Accs:', this.accounts);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
  }
  getInvoices() {
    this.salesService.getAllInvoices(1, 100, '', true).subscribe((res: any) => {
      this.invoices = res.result.data.filter(
        (invoice: any) =>
          invoice.isDeleted === false && invoice.status != 'Paid'
      );
      console.log('Invoices : ', this.invoices);
    });
  }
  extractLeafAccounts(nodes: any[]): any[] {
    let result: any[] = [];
    for (const node of nodes) {
      if (node.isParent === false) {
        result.push(node);
      }
      if (Array.isArray(node.children) && node.children.length > 0) {
        result = result.concat(this.extractLeafAccounts(node.children));
      }
    }

    return result;
  }

  extractLeafCostCenter(nodes: any[]): any[] {
    let result: any[] = [];

    for (const node of nodes) {
      if (node.isParent === false) {
        result.push(node);
      }
      if (node.children && node.children.length > 0) {
        result = result.concat(this.extractLeafCostCenter(node.children));
      }
    }
    return result;
  }
  addSupplyReceipt() {
    if (this.addSupplyReceiptForm.invalid) {
      this.addSupplyReceiptForm.markAllAsTouched();
      this.checkFormErrors(this.addSupplyReceiptForm);
      return;
    }
    if (this.isEditMode && this.currentSupplyReceiptId !== null) {
      this.finTreeService
        .updateSupplyReceipt(
          this.currentSupplyReceiptId,
          this.addSupplyReceiptForm.value
        )
        .subscribe({
          next: () => {
            this.loadSupplyReceipts();
            this.addSupplyReceiptForm.reset({
              paymentType: 'Cash',
              date: new Date().toISOString().substring(0, 10),
              hasInvoice: false,
              invoiceId: { value: null, disabled: true },
            });
            this.addSupplyReceiptForm.markAsPristine();
            this.addSupplyReceiptForm.markAsUntouched();

            this.isEditMode = false;
            this.currentSupplyReceiptId = null;
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل ايصال التوريد بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
          },
        });
    } else {
      this.finTreeService
        .addSupplyReceipt(this.addSupplyReceiptForm.value)
        .subscribe({
          next: (res: any) => {
            this.receiptNumber = res.result.receiptNUmber;
            this.receiptData = res.results;
            this.amountInWords = this.convertToArabicWords(
              this.addSupplyReceiptForm.value.amount
            );
            console.log(res);
            console.log(this.addSupplyReceiptForm.value);
            this.loadSupplyReceipts();
            // this.generateCombinedPDF();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة ايصال التوريد بنجاح',
            });
            // this.closeModal();
            this.addSupplyReceiptForm.reset({
              paymentType: 'Cash',
              date: new Date().toISOString().substring(0, 10),
              hasInvoice: false,
              invoiceId: { value: null, disabled: true },
            });
            this.addSupplyReceiptForm.markAsPristine();
            this.addSupplyReceiptForm.markAsUntouched();

            this.addSupplyReceiptForm.get('paymentType')?.setValue('Cash');
            this.addSupplyReceiptForm
              .get('date')
              ?.setValue(new Date().toISOString().substring(0, 10));
          },
          error: (err) => {
            console.error('فشل الإضافة:', err);
          },
        });
    }
  }
  supplyReceipt!: any;
  editSupplyReceipt(id: number) {
    this.isEditMode = true;
    this.currentSupplyReceiptId = id;

    this.finTreeService.getSupplyReceiptById(id).subscribe({
      next: (data) => {
        console.log('data', data);
        this.supplyReceipt = data.result;
        console.log(this.supplyReceipt);
        this.addSupplyReceiptForm.patchValue({
          date: this.supplyReceipt.date,
          treasuryId: this.supplyReceipt.treasuryId,
          receivedFrom: this.supplyReceipt.receivedFrom,
          accountId: this.supplyReceipt.accountId,
          amount: this.supplyReceipt.amount,
          costCenterId: this.supplyReceipt.costCenterId,
          description: this.supplyReceipt.description,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addSupplyReceiptModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الإيصال:', err);
      },
    });
  }
  deleteSupplyReceipt(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا الإيصال؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.finTreeService.deleteSupplyReceipt(id).subscribe({
          next: () => {
            this.loadSupplyReceipts();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: 'تم حذف ايصال التوريد بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
          },
        });
      }
    });
  }
  restoreSupplyReceipt(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد الغاء حذف هذا الإيصال؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، الغاء الحذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.finTreeService.deleteSupplyReceipt(id).subscribe({
          next: () => {
            this.loadSupplyReceipts();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الغاء الحذف بنجاح',
              detail: 'تم الغاء حذف ايصال التوريد بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الغاء الحذف:', err);
          },
        });
      }
    });
  }
  // Helpers
  generateCombinedPDF() {
    const opt = {
      margin: 0.5,
      filename: `إيصال-توريد-رقم-${this.receiptNumber}.pdf`,
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' as const },
    };

    html2pdf().from(this.printSection.nativeElement).set(opt).save();
  }
  printedRecipt!: any;
  convertToArabicWords(amount: number): string {
    const ones = [
      '',
      'واحد',
      'اثنان',
      'ثلاثة',
      'أربعة',
      'خمسة',
      'ستة',
      'سبعة',
      'ثمانية',
      'تسعة',
    ];
    const tens = [
      '',
      'عشرة',
      'عشرون',
      'ثلاثون',
      'أربعون',
      'خمسون',
      'ستون',
      'سبعون',
      'ثمانون',
      'تسعون',
    ];
    const teens = [
      'عشرة',
      'أحد عشر',
      'اثنا عشر',
      'ثلاثة عشر',
      'أربعة عشر',
      'خمسة عشر',
      'ستة عشر',
      'سبعة عشر',
      'ثمانية عشر',
      'تسعة عشر',
    ];
    const hundreds = [
      '',
      'مئة',
      'مئتان',
      'ثلاثمئة',
      'أربعمئة',
      'خمسمئة',
      'ستمئة',
      'سبعمئة',
      'ثمانمئة',
      'تسعمئة',
    ];
    const scales = ['', 'ألف', 'مليون', 'مليار'];
    const scalesPlural = ['', 'آلاف', 'ملايين', 'مليارات'];

    function groupToWords(n: number): string {
      const h = Math.floor(n / 100);
      const t = Math.floor((n % 100) / 10);
      const u = n % 10;
      const parts = [];

      if (h > 0) parts.push(hundreds[h]);

      if (t > 1) {
        if (u > 0) parts.push(`${ones[u]} و${tens[t]}`);
        else parts.push(tens[t]);
      } else if (t === 1) {
        parts.push(teens[u]);
      } else if (u > 0) {
        parts.push(ones[u]);
      }

      return parts.join(' و ');
    }

    function integerToWords(n: number): string {
      if (n === 0) return 'صفر';

      const str = n.toString();
      const groups = [];
      for (let i = str.length; i > 0; i -= 3) {
        const start = Math.max(i - 3, 0);
        const group = parseInt(str.substring(start, i), 10);
        groups.unshift(group);
      }

      const parts: string[] = [];

      const groupCount = groups.length;
      for (let i = 0; i < groupCount; i++) {
        const group = groups[i];
        if (group === 0) continue;

        const words = groupToWords(group);
        const scaleIndex = groupCount - i - 1;
        let scaleWord = '';

        if (scaleIndex > 0) {
          if (group === 1) {
            scaleWord = scales[scaleIndex];
          } else if (group === 2) {
            scaleWord = scales[scaleIndex] + 'ان';
          } else if (group >= 3 && group <= 10) {
            scaleWord = scalesPlural[scaleIndex];
          } else {
            scaleWord = scales[scaleIndex];
          }
        }

        parts.push(words + (scaleWord ? ` ${scaleWord}` : ''));
      }

      return parts.join(' و ');
    }

    const integerPart = Math.floor(amount);
    const fractionPart = Math.round((amount - integerPart) * 100);

    let result = `فقط وقدره ${integerToWords(integerPart)} جنيه`;
    if (fractionPart > 0) {
      result += ` و${integerToWords(fractionPart)} قرش`;
    }

    return result + ' لا غير';
  }
  search() {
    this.loadSupplyReceipts();
  }
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadSupplyReceipts();
  }
  //
  getAccountNameById(id: number): string {
    if (!this.accounts || !Array.isArray(this.accounts)) return '';
    const account = this.accounts.find((account: any) => account.id === id);
    return account ? account.nameAR : '';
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
  getAccountGuidanceName(name: string) {
    switch (name) {
      case 'Treasury':
        return 'الخزينة';
      case 'Banks':
        return 'البنوك';
      case 'Stores':
        return 'المخازن';
      case 'Revenues':
        return 'الإيرادات';
      case 'Accrual':
        return 'الاستحقاق';
      case 'OpeningEntry':
        return 'قيد افتتاحي';
      case 'ClosingEntry':
        return 'قيد اقفال';
      case 'CompoundEntry':
        return 'قيد مركب';
      case 'DoubleEntry':
        return 'قيد مزدوج';
      default:
        return name;
    }
  }
  generateSupplyReceiptPDFById(id: number) {
    this.finTreeService.getSupplyReceiptById(id).subscribe({
      next: (res) => {
        if (res?.isSuccess) {
          this.printedSupplyReceipt = res.result;
          this.amountInWords = this.convertToArabicWords(
            this.printedSupplyReceipt.amount
          );

          setTimeout(() => {
            const element = document.getElementById('printableSupplyReceipt');
            if (!element) return;

            element.classList.remove('d-none');
            document.body.classList.add('print-mode');

            const options = {
              margin: 0.5,
              filename: `إيصال توريد رقم-${this.printedSupplyReceipt.supplyReceiptNumber}.pdf`,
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
        }
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إيصال التوريد:', err);
      },
    });
  }
  invoiceData!: any;
  onInvoiceSelected() {
    const invoiceId = this.addSupplyReceiptForm.value.invoiceId;
    if (!invoiceId) {
      this.addSupplyReceiptForm
        .get('amount')
        ?.setValidators([
          Validators.required,
          Validators.pattern('^[0-9]*$'),
          Validators.min(1),
        ]);
      this.addSupplyReceiptForm.get('amount')?.updateValueAndValidity();
      return;
    }

    this.salesService.getInvoiceById(invoiceId).subscribe({
      next: (res) => {
        this.invoiceData = res.result;
        console.log('Invoice Data : ', this.invoiceData);

        const maxRemaining = Number(this.invoiceData?.remainingAmount ?? 0);

        const amountControl = this.addSupplyReceiptForm.get('amount');
        amountControl?.setValidators([
          Validators.required,
          Validators.pattern('^[0-9]*$'),
          Validators.min(1),
          Validators.max(maxRemaining),
        ]);
        amountControl?.updateValueAndValidity();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الفاتورة:', err);
      },
    });
  }

  resetFormOnClose() {
    this.addSupplyReceiptForm.reset({
      paymentType: 'Cash',
      date: new Date().toISOString().substring(0, 10),
      hasInvoice: false,
      invoiceId: { value: null, disabled: true },
    });
    this.addSupplyReceiptForm.markAsPristine();
    this.addSupplyReceiptForm.markAsUntouched();
    this.isEditMode = false;
    this.currentSupplyReceiptId = null;
  }
}
