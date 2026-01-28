import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import html2pdf from 'html2pdf.js';
import { MessageService } from 'primeng/api';
import { FinanceService } from '../../../core/services/finance.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
declare var bootstrap: any;
@Component({
  selector: 'app-treasury',
  templateUrl: './treasury.component.html',
  styleUrl: './treasury.component.css',
  providers: [MessageService],
})
export class TreasuryComponent {
  closeTreasuryForm!: FormGroup;
  recloseTreasuryForm!: FormGroup;
  openTreasuryForm!: FormGroup;
  treasuryReportForm!: FormGroup;
  treasuries: any[] = [];
  movements: any[] = [];
  enabledTreasuries: any;
  disabledTreasuries: any;
  accounts: any[] = [];
  treasuryReportData: any = null;
  userName = sessionStorage.getItem('fullName');
  userRole: string | null = null;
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
  constructor(
    private fb: FormBuilder,
    private financialService: FinanceService,
    private settingService: SysSettingsService,
    private toastrService: MessageService
  ) {
    this.closeTreasuryForm = this.fb.group({
      closeInDate: [new Date().toISOString().substring(0, 10)], //Today date validator
      treasuryId: ['', Validators.required],
    });
    this.recloseTreasuryForm = this.fb.group({
      movementId: ['', Validators.required],
      treasuryId: ['', Validators.required],
      notes: [''],
    });
    this.openTreasuryForm = this.fb.group({
      movementId: ['', Validators.required],
      treasuryId: ['', Validators.required],
      notes: [''],
    });
    this.treasuryReportForm = this.fb.group({
      treasuryId: ['', Validators.required],
      movementId: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.getTreasuries();
    this.getEnabledTreasuries();
    this.getDisabledTreasuries();
    this.getAccounts();
    this.userRole = sessionStorage.getItem('role');
  }
  submitCloseTreasury() {
    this.financialService
      .disableTreasury(
        this.closeTreasuryForm.value.treasuryId,
        this.closeTreasuryForm.value.closeInDate
      )
      .subscribe({
        next: (res: any) => {
          console.log(res);
          this.getTreasuries();
          console.log(this.closeTreasuryForm.value.treasuryId);
          console.log('تم الإغلاق بنجاح');
          this.toastrService.add({
            severity: 'success',
            summary: 'تمت العملية',
            detail: 'تم الإغلاق بنجاح',
          });
        },
        error: (err) => {
          console.log(this.closeTreasuryForm.value.treasuryId);
          console.error('فشل الإغلاق:', err);
        },
      });
  }
  reCloseTreasury() {
    this.financialService
      .reDesaibleTreasury(this.recloseTreasuryForm.value.movementId)
      .subscribe({
        next: (res: any) => {
          console.log(res);
          this.getTreasuries();
          console.log(this.recloseTreasuryForm.value.movementId);
          console.log('تم إعادة الإغلاق بنجاح');
          this.toastrService.add({
            severity: 'success',
            summary: 'تمت العملية',
            detail: 'تم إعادة الإغلاق بنجاح',
          });
        },
        error: (err) => {
          console.log(this.closeTreasuryForm.value.movementId);
          console.error('فشل الإغلاق:', err);
          this.toastrService.add({
            severity: 'error',
            summary: 'حدث خطأ',
            detail: 'فشل الإغلاق',
          });
        },
      });
  }
  submitOpenTreasury() {
    this.financialService
      .enableTreasury(this.openTreasuryForm.value.movementId)
      .subscribe({
        next: (res: any) => {
          console.log(res);
          this.getTreasuries();
          console.log(this.openTreasuryForm.value.movementId);
          console.log('تم فتح الخزينة بنجاح');
          this.toastrService.add({
            severity: 'success',
            summary: 'تمت العملية',
            detail: 'تم فتح الخزينة بنجاح',
          });
        },
        error: (err) => {
          console.log(this.openTreasuryForm.value.movementId);
          console.error('فشل فتح الخزينة:', err);
          this.toastrService.add({
            severity: 'error',
            summary: 'حدث خطأ',
            detail: 'فشل فتح الخزينة',
          });
        },
      });
    this.openTreasuryForm.reset();
  }
  //
  getTreasuries() {
    this.financialService.getTreasuries(1, 100).subscribe({
      next: (res: any) => {
        this.treasuries = res.result.data;
        console.log('Treasures', this.treasuries);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  onTreasuryChange(event: Event) {
    const treasuryId = +(event.target as HTMLSelectElement).value;
    const selectedTreasury = this.treasuries.find((t) => t.id === treasuryId);
    console.log('treasuryId', treasuryId);
    this.financialService.getTreasuriesMovements().subscribe({
      next: (res: any) => {
        this.movements = res.result.data.filter(
          (m: any) => m.treasuryId === treasuryId
        );
        console.log('Movements', this.movements);
      },
      error: (err) => {
        console.log(err);
      },
    });
    console.log('selectedTreasury', selectedTreasury);
    this.treasuryReportForm.patchValue({ movementId: '' });
    console.log('treasuryReportForm', this.treasuryReportForm.value);
  }
  getEnabledTreasuries() {
    this.financialService.getEnabledTreasuries().subscribe({
      next: (res: any) => {
        this.enabledTreasuries = res.result;
        console.log('Enabled Treasures', this.enabledTreasuries);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  getDisabledTreasuries() {
    this.financialService.getDisabledTreasuries().subscribe({
      next: (res: any) => {
        this.disabledTreasuries = res.result;
        console.log('Disabled Treasures', this.disabledTreasuries);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  //
  // showTreasuryReport() {
  //   const treasuryId = this.treasuryReportForm.value.treasuryId;
  //   const movementId = this.treasuryReportForm.value.movementId;

  //   if (!treasuryId) return;

  //   this.financialService.getTreasuriesMovements(treasuryId).subscribe(res => {
  //     if (res.isSuccess) {
  //       this.treasuryReportData = res.results;
  //       const modal = new bootstrap.Modal(document.getElementById('openTreasuryReportModal'));
  //       modal.show();
  //     }
  //   });
  // }
  showTreasuryReport() {
    const movementId = this.treasuryReportForm.value.movementId;
    console.log(movementId);

    if (!movementId) return;

    this.financialService.getTreasuryMovementById(movementId).subscribe({
      next: (res: any) => {
        this.treasuryReportData = res.result;
        const transactions = this.treasuryReportData.transactions;

        if (transactions && transactions.length > 0) {
          const modal = new bootstrap.Modal(
            document.getElementById('openTreasuryReportModal')!
          );
          modal.show();
        } else {
          console.error('لا يوجد حركات هنا');
          this.toastrService.add({
            severity: 'error',
            summary: 'حدث خطأ',
            detail: 'لا يوجد عمليات في هذه الحركة.',
          });
          return;
        }
      },
      error: (err) => {
        console.error(err);
      },
    });
  }

  get creditTransactions() {
    return (
      this.treasuryReportData?.transactions.filter((t: any) => t.credit > 0) ||
      []
    );
  }

  get debitTransactions() {
    return (
      this.treasuryReportData?.transactions.filter((t: any) => t.debit > 0) ||
      []
    );
  }
  getAbsolute(value: number): number {
    return Math.abs(value);
  }

  printTreasuryReport() {
    setTimeout(() => {
      const element = document.getElementById('printable-treasury-report');
      if (!element) return;

      const treasury =
        this.treasuryReportData.treasuryName +
        ' رقم ' +
        this.treasuryReportData.treasuryNumber;

      element.classList.remove('d-none');
      document.body.classList.add('print-mode');

      const opt = {
        margin: 0.3,
        filename: `كشف حركة ${treasury}.pdf`,
        image: { type: 'jpeg' as const, quality: 0.98 },
        html2canvas: { scale: 2, useCORS: true },
        jsPDF: {
          unit: 'in',
          format: 'a4',
          orientation: 'landscape' as const,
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
    }, 300);
  }

  getAccounts() {
    this.financialService.GetAccountTreeHierarchicalData('').subscribe({
      next: (res: any) => {
        console.log('Response:', res);
        this.accounts = this.extractLeafAccounts(res.result);
        console.log('Accs:', this.accounts);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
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

  getAccountName(id: number): string {
    if (!this.accounts || !Array.isArray(this.accounts)) return '---';
    return this.accounts.find((s) => s.id === id)?.nameAR || '---';
  }
}
