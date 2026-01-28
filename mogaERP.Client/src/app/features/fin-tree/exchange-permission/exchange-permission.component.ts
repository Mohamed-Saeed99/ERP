import { Component, ViewChild, ElementRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { FinanceService } from '../../../core/services/finance.service';
import html2pdf from 'html2pdf.js';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
import { InventoryService } from '../../../core/services/inventory.service';
declare var bootstrap: any;
@Component({
  selector: 'app-exchange-permission',
  templateUrl: './exchange-permission.component.html',
  styleUrl: './exchange-permission.component.css',
  providers: [MessageService],
})
export class ExchangePermissionComponent {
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
  currentExchangePermissionId: number | null = null;
  isFilter: boolean = false;
  //
  receiptNumber!: number;
  receiptData!: any;
  amountInWords!: string;
  //
  exchangePermissions!: any;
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
  addExchangePermissionForm!: FormGroup;
  //
  printedPermission!: any;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private finTreeService: FinanceService,
    private invintoryService: InventoryService,
    private messageService: MessageService
  ) {
    this.addExchangePermissionForm = this.fb.group({
      date: [this.formatDateTimeLocal(new Date()), Validators.required],
      treasuryId: [null, Validators.required],
      receivedFrom: ['', Validators.required],
      accountId: [null, Validators.required],
      amount: ['', Validators.required],
      costCenterId: [null],
      hasReceiptPermission: [false],
      receiptPermissionId: [{ value: null, disabled: true }],
      notes: [''],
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
    this.loadExchangePermissions();
    this.getTreasury();
    this.getCostCenters();
    this.getAccounts();
    this.getReceipts();
    this.userRole = sessionStorage.getItem('role');
    this.addExchangePermissionForm
      .get('hasReceiptPermission')
      ?.valueChanges.subscribe((checked) => {
        const invoiceControl = this.addExchangePermissionForm.get(
          'receiptPermissionId'
        );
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

  loadExchangePermissions() {
    this.finTreeService
      .getDispensePermissions(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe({
        next: (response: any) => {
          this.exchangePermissions = response.result.data;
          this.totalCount = response.result.totalCount;
          console.log('Exchange Permissions : ', this.exchangePermissions);
        },
        error: (error) => {
          console.log(error);
        },
      });
  }
  trackByExchangePermission(id: number, index: number) {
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
  getReceipts() {
    this.invintoryService
      .getReciptPermissions(1, 100, '', 'Id', true)
      .subscribe({
        next: (res: any) => {
          this.invoices = res.result.data.filter(
            (invoice: any) =>
              invoice.isDeleted === false &&
              invoice.purchaseOrderId !== null &&
              invoice.isPaid !== true
          );
          console.log('Invoices : ', this.invoices);
        },
        error: (err: any) => {
          console.log(err);
        },
      });
  }
  getAccountNameById(id: number): string {
    if (!this.accounts || !Array.isArray(this.accounts)) return '';
    const account = this.accounts.find((acc: any) => acc.id === id);
    return account ? account.nameAR : '';
  }

  getCostCenterNameById(id: number): string {
    if (!this.costCenters || !Array.isArray(this.costCenters)) return '';
    const costCenter = this.costCenters.find((cc: any) => cc.id === id);
    return costCenter ? costCenter.nameAR : '';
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
  addPermission() {
    if (this.addExchangePermissionForm.invalid) {
      this.addExchangePermissionForm.markAllAsTouched();
      return;
    }

    const formData = this.addExchangePermissionForm.value;
    if (this.isEditMode && this.currentExchangePermissionId) {
      this.finTreeService
        .updateDispensePermission(this.currentExchangePermissionId, formData)
        .subscribe({
          next: () => {
            this.loadExchangePermissions();
            console.log('تم التعديل بنجاح');
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل إذن الصرف بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
          },
        });
    } else {
      this.finTreeService.addDispensePermission(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          this.amountInWords = this.convertToArabicWords(formData.amount);
          this.loadExchangePermissions();
          // this.generateCombinedPDF();
          this.addExchangePermissionForm.reset({
            date: new Date().toISOString().substring(0, 10),
            hasReceiptPermission: false,
            receiptPermissionId: { value: null, disabled: true },
          });
          this.addExchangePermissionForm.markAsPristine();
          this.addExchangePermissionForm.markAsUntouched();

          this.isEditMode = false;
          this.messageService.add({
            severity: 'success',
            summary: 'تم الإضافة بنجاح',
            detail: 'تم إضافة إذن الصرف بنجاح',
          });
          this.addExchangePermissionForm.reset({
            date: new Date().toISOString().substring(0, 10),
            hasReceiptPermission: false,
            receiptPermissionId: { value: null, disabled: true },
          });
          this.addExchangePermissionForm.markAsPristine();
          this.addExchangePermissionForm.markAsUntouched();
          this.isEditMode = false;
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  permission!: any;
  editPermission(id: number) {
    this.isEditMode = true;
    this.currentExchangePermissionId = id;

    this.finTreeService.getDispensePermissionById(id).subscribe({
      next: (data) => {
        console.log('Data', data);
        this.permission = data.result;
        console.log(this.permission);
        this.addExchangePermissionForm.patchValue({
          supplierId: this.permission.supplierId,
          treasuryId: this.permission.treasuryId,
          accountId: this.permission.accountId,
          costCenterId: this.permission.costCenterId,
          documentNumber: this.permission.documentNumber,
          date: this.permission.dailyRestriction.restrictionDate,
          amount: this.permission.amount,
          items: this.permission.items,
          storeId: this.permission.storeId,
          notes: this.permission.notes,
          purchaseRequestId: this.permission.purchaseRequestId,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addPermissionModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الصرف:', err);
      },
    });
  }
  deletePermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف إذن الصرف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.finTreeService.deleteDispensePermission(id).subscribe({
          next: () => {
            this.loadExchangePermissions();
            console.log('تم الحذف بنجاح');
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: 'تم حذف إذن الصرف بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل حذف إذن الصرف:', err);
          },
        });
      }
    });
  }
  restorePermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من الغاء حذف إذن الصرف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، الغاء الحذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.finTreeService.deleteDispensePermission(id).subscribe({
          next: () => {
            this.loadExchangePermissions();
            console.log('تم الغاء الحذف بنجاح');
            this.messageService.add({
              severity: 'success',
              summary: 'تم الغاء الحذف بنجاح',
              detail: 'تم الغاء حذف إذن الصرف بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الغاء حذف إذن الصرف:', err);
          },
        });
      }
    });
  }
  generateExchangePermissionPDFById(id: number) {
    this.finTreeService.getDispensePermissionById(id).subscribe({
      next: (res) => {
        if (res?.isSuccess) {
          this.printedPermission = res.result;
          this.amountInWords = this.convertToArabicWords(
            this.printedPermission.amount
          );

          setTimeout(() => {
            const element = document.getElementById(
              'printableExchangePermission'
            );
            if (!element) return;

            element.classList.remove('d-none');
            document.body.classList.add('print-mode');

            const options = {
              margin: 0.5,
              filename: `إذن صرف رقم-${this.printedPermission.dispensePermissionNumber}.pdf`,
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
        console.error('فشل تحميل بيانات إذن الصرف:', err);
      },
    });
  }

  // Helpers
  generateCombinedPDF() {
    const opt = {
      margin: 0.5,
      filename: `إذن-صرف-رقم-${this.receiptNumber}.pdf`,
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' as const },
    };

    html2pdf().from(this.printSection.nativeElement).set(opt).save();
  }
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
    this.loadExchangePermissions();
  }
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadExchangePermissions();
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
  invoiceData!: any;
  onInvoiceSelected() {
    const invoiceId = this.addExchangePermissionForm.value.receiptPermissionId;
    if (!invoiceId) {
      this.addExchangePermissionForm
        .get('amount')
        ?.setValidators([
          Validators.required,
          Validators.pattern('^[0-9]*$'),
          Validators.min(1),
        ]);
      this.addExchangePermissionForm.get('amount')?.updateValueAndValidity();
      return;
    }

    this.invintoryService.getReciptPermissionById(invoiceId).subscribe({
      next: (res: any) => {
        this.invoiceData = res.result;
        console.log('Invoice Data : ', this.invoiceData);

        const maxRemaining = Number(this.invoiceData?.remainingAmount ?? 0);

        const amountControl = this.addExchangePermissionForm.get('amount');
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
    this.addExchangePermissionForm.reset({
      date: new Date().toISOString().substring(0, 10),
      hasReceiptPermission: false,
      receiptPermissionId: { value: null, disabled: true },
    });
    this.addExchangePermissionForm.markAsPristine();
    this.addExchangePermissionForm.markAsUntouched();
    this.isEditMode = false;
    this.currentExchangePermissionId = null;
  }
}
