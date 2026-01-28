import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { Banks } from '../../../../core/models/system-settings/banks';
import { FinanceService } from '../../../../core/services/finance.service';
import { Treasuries } from '../../../../core/models/system-settings/treasuries';
import { SysSettingsService } from '../../../../core/services/sys-settings.service';
import Swal from 'sweetalert2';
declare var bootstrap: any;
@Component({
  selector: 'app-treasuries',
  templateUrl: './treasuries.component.html',
  styleUrl: './treasuries.component.css',
  providers: [MessageService],
})
export class TreasuriesComponent {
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
  currentTreasuryId!: any;
  isFilter: boolean = false;
  //
  treasuries: Treasuries[] = [];
  accounts: any[] = [];
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  addTreasuryForm: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private service: SysSettingsService,
    private toastService: MessageService,
    private financeService: FinanceService
  ) {
    this.addTreasuryForm = this.fb.group({
      accountId: [null, Validators.required],
      name: ['', Validators.required],
      currency: ['', Validators.required],
      openingBalance: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.loadTreasuries();
    this.loadAccounts();
    this.userRole = sessionStorage.getItem('role');
  }
  // CRUD
  loadTreasuries() {
    this.service
      .getTreasuries(this.currentPage, this.pageSize, this.searchTerm, true)
      .subscribe((res) => {
        this.treasuries = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log(this.treasuries);
      });
  }
  loadAccounts() {
    this.financeService.getAllAccounts().subscribe((res) => {
      this.accounts = this.extractLeafAccounts(res.result);
      console.log(this.accounts);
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
  trackByTreasury(index: number, treasury: any): number {
    return treasury.id;
  }

  addTreasury() {
    if (this.addTreasuryForm.invalid) {
      this.addTreasuryForm.markAllAsTouched();
      return;
    }

    const formData = this.addTreasuryForm.value;

    if (this.isEditMode && this.currentTreasuryId !== null) {
      this.service
        .updateTreasuries(this.currentTreasuryId, formData)
        .subscribe({
          next: (res: any) => {
            this.loadTreasuries();
            this.addTreasuryForm.reset();
            this.isEditMode = false;
            this.currentTreasuryId = null;
            this.toastService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل الخزينة بنجاح',
            });
            setTimeout(() => {
              const modalElement = document.getElementById('addTreasuryModal');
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
      this.service.addTreasuries(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          console.log(this.addTreasuryForm.value);

          this.loadTreasuries();
          this.addTreasuryForm.reset();
          if (res.isSuccess == true) {
            this.toastService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة الخزينة بنجاح',
            });
          } else {
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة الخزينة',
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  Treasury!: any;
  editTreasury(id: number) {
    this.isEditMode = true;
    this.currentTreasuryId = id;

    this.service.getTreasuriesById(id).subscribe({
      next: (data: any) => {
        this.Treasury = data.result;
        this.addTreasuryForm.patchValue({
          name: this.Treasury.name,
          accountId: this.Treasury.accountId,
          currency: this.Treasury.currency,
          openingBalance: this.Treasury.openingBalance,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addTreasuryModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الخزينة:', err);
      },
    });
  }
  deleteTreasury(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا الخزينة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result: any) => {
      if (result.isConfirmed) {
        this.service.deleteTreasuries(id).subscribe({
          next: (res: any) => {
            this.loadTreasuries();
            if (res.isSuccess == true) {
              this.toastService.add({
                severity: 'success',
                summary: 'تم الحذف بنجاح',
                detail: 'تم حذف الخزينة بنجاح',
              });
            } else {
              this.toastService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: 'فشل حذف الخزينة',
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

  // Paginatoin helpers
  search() {
    this.loadTreasuries();
  }
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadTreasuries();
  }
  //
  resetForm() {
    this.addTreasuryForm.reset();
    this.isEditMode = false;
  }
}
