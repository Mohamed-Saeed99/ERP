import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { FinanceService } from '../../../../core/services/finance.service';
import { AccountingGuidance } from '../../../../core/models/system-settings/accountingGuidance';
import { SysSettingsService } from '../../../../core/services/sys-settings.service';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
declare var bootstrap: any;
@Component({
  selector: 'app-accounting-guide',
  templateUrl: './accounting-guide.component.html',
  styleUrl: './accounting-guide.component.css',
  providers: [MessageService],
})
export class AccountingGuideComponent {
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
  currentAccountId!: any;
  accountData!: any;
  isFilter: boolean = false;
  //
  accounts: AccountingGuidance[] = [];
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  addAccountForm: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private service: SysSettingsService,
    private toastService: MessageService
  ) {
    this.addAccountForm = this.fb.group({
      name: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.loadAccounts();
    this.userRole = sessionStorage.getItem('role');
  }
  // CRUD
  loadAccounts() {
    this.service
      .getAccountingGuidance(
        this.currentPage,
        this.pageSize,
        this.searchTerm,
        true
      )
      .subscribe((res) => {
        this.accounts = res.result;
        this.totalCount = res.totalCount;
        console.log(this.accounts);
      });
  }
  trackByAccount(index: number, account: any): number {
    return account.id;
  }
  addAccountGuidance() {
    if (this.addAccountForm.invalid) {
      this.addAccountForm.markAllAsTouched();
      return;
    }

    const formData = this.addAccountForm.value;

    if (this.isEditMode && this.currentAccountId !== null) {
      this.service
        .updateAccountingGuidance(this.currentAccountId, formData)
        .subscribe({
          next: () => {
            this.loadAccounts();
            this.toastService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل التوجيه المحاسبي بنجاح',
            });
            setTimeout(() => {
              const modalElement = document.getElementById(
                'addAccountGuidanceModal'
              );
              if (modalElement) {
                const modalInstance = bootstrap.Modal.getInstance(modalElement);
                modalInstance?.hide();
              }
              this.resetForm();
            }, 2000);
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'فشل التعديل',
              detail: 'فشل تعديل التوجيه المحاسبي',
            });
          },
        });
    } else {
      this.service.addAccountingGuidance(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          console.log(this.addAccountForm.value);
          if (res.isSuccess == true) {
            this.toastService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة التوجيه المحاسبي بنجاح',
            });
            this.addAccountForm.reset();
          } else {
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة التوجيه المحاسبي',
            });
          }
          this.loadAccounts();
          // setTimeout(() => {
          //   const modalElement = document.getElementById('addAccountGuidanceModal');
          //   if (modalElement) {
          //     const modalInstance = bootstrap.Modal.getInstance(modalElement);
          //     modalInstance?.hide();
          //   }
          //   this.resetForm();
          // }, 2000);
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.toastService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: 'فشل إضافة التوجيه المحاسبي',
          });
        },
      });
    }
  }
  editAccountGuidance(id: number) {
    this.isEditMode = true;
    this.currentAccountId = id;
    this.service.getAccountingGuidanceById(id).subscribe({
      next: (data: any) => {
        this.accountData = data.result;
        this.addAccountForm.patchValue({
          name: this.accountData.name,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addAccountingGuidanceModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات التوجيه المحاسبي:', err);
      },
    });
  }
  deleteAccountGuidance(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا التوجيه المحاسبي؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteAccountingGuidance(id).subscribe({
          next: () => {
            this.loadAccounts();
            this.toastService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: 'تم حذف التوجيه المحاسبي بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: 'فشل حذف التوجيه المحاسبي',
            });
          },
        });
      }
    });
  }
  // Paginatoin helpers
  search() {
    this.loadAccounts();
  }
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadAccounts();
  }
  //
  resetForm() {
    this.addAccountForm.reset();
    this.isEditMode = false;
  }
}
