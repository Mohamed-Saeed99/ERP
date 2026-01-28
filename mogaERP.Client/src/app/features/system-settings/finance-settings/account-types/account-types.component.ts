import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { SysSettingsService } from '../../../../core/services/sys-settings.service';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
import { FinanceService } from '../../../../core/services/finance.service';
export declare var bootstrap: any;
@Component({
  selector: 'app-account-types',
  templateUrl: './account-types.component.html',
  styleUrl: './account-types.component.css',
  providers: [MessageService],
})
export class AccountTypesComponent {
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
  accountTypes!: any;
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  addAccountTypeForm!: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private service: FinanceService,
    private toastService: MessageService
  ) {
    this.addAccountTypeForm = this.fb.group({
      nameAR: ['', Validators.required],
      nameEN: ['', Validators.required],
      isActive: [true, Validators.required],
      description: [''],
    });
  }
  ngOnInit(): void {
    this.loadAccounts();
    this.userRole = sessionStorage.getItem('role');
  }
  // CRUD
  loadAccounts() {
    this.service
      .getAllAccountTypes(
        this.currentPage,
        this.pageSize,
        this.searchTerm,
        true
      )
      .subscribe((res) => {
        this.accountTypes = res.result.data;
        this.totalCount = res.totalCount;
        console.log(this.accountTypes);
      });
  }
  trackByAccountType(index: number, accountType: any): number {
    return accountType.id;
  }
  addAccountType() {
    if (this.addAccountTypeForm.invalid) {
      this.addAccountTypeForm.markAllAsTouched();
      return;
    }

    const formData = this.addAccountTypeForm.value;

    if (this.isEditMode && this.currentAccountId !== null) {
      this.service
        .updateAccountType(this.currentAccountId, formData)
        .subscribe({
          next: () => {
            this.loadAccounts();
            this.toastService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل نوع الحساب بنجاح',
            });
            setTimeout(() => {
              const modalElement = document.getElementById(
                'addAccountTypeModal'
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
              detail: 'فشل تعديل نوع الحساب',
            });
          },
        });
    } else {
      this.service.addAccountType(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          console.log(this.addAccountTypeForm.value);
          if (res.isSuccess == true) {
            this.toastService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة نوع الحساب بنجاح',
            });
            this.addAccountTypeForm.reset();
          } else {
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة نوع الحساب',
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
            detail: 'فشل إضافة نوع الحساب',
          });
        },
      });
    }
  }
  editAccountType(id: number) {
    this.isEditMode = true;
    this.currentAccountId = id;
    this.service.getAccountTypeById(id).subscribe({
      next: (data: any) => {
        this.accountData = data.result;
        this.addAccountTypeForm.patchValue({
          nameAR: this.accountData.nameAR,
          nameEN: this.accountData.nameEN,
          isActive: this.accountData.isActive,
          description: this.accountData.description,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addAccountTypeModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات نوع الحساب:', err);
      },
    });
  }
  deleteAccountType(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا نوع الحساب؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteAccountType(id).subscribe({
          next: () => {
            this.loadAccounts();
            this.toastService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: 'تم حذف نوع الحساب بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: 'فشل حذف نوع الحساب',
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
    this.addAccountTypeForm.reset();
    this.isEditMode = false;
  }
}
