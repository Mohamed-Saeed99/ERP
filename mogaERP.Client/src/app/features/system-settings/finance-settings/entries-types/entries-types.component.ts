import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
import { FinanceService } from '../../../../core/services/finance.service';
import { SysSettingsService } from '../../../../core/services/sys-settings.service';
export declare var bootstrap: any;

@Component({
  selector: 'app-entries-types',
  templateUrl: './entries-types.component.html',
  styleUrl: './entries-types.component.css',
  providers: [MessageService],
})
export class EntriesTypesComponent {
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
  entriesTypes!: any;
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  addEntriesTypeForm!: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private service: SysSettingsService,
    private toastService: MessageService
  ) {
    this.addEntriesTypeForm = this.fb.group({
      name: ['', Validators.required],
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
      .getEntriesTypes(this.currentPage, this.pageSize, this.searchTerm, true)
      .subscribe((res) => {
        this.entriesTypes = res.result;
        this.totalCount = res.totalCount;
        console.log(this.entriesTypes);
      });
  }
  trackByEntriesType(index: number, entriesType: any): number {
    return entriesType.id;
  }
  addEntriesType() {
    if (this.addEntriesTypeForm.invalid) {
      this.addEntriesTypeForm.markAllAsTouched();
      return;
    }

    const formData = this.addEntriesTypeForm.value;

    if (this.isEditMode && this.currentAccountId !== null) {
      this.service
        .updateEntriesTypes(this.currentAccountId, formData)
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
                'addEntriesTypeModal'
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
      this.service.addEntriesTypes(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          console.log(this.addEntriesTypeForm.value);
          if (res.isSuccess == true) {
            this.toastService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة نوع الحساب بنجاح',
            });
            this.addEntriesTypeForm.reset();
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
  editEntriesType(id: number) {
    this.isEditMode = true;
    this.currentAccountId = id;
    this.service.getEntriesTypesById(id).subscribe({
      next: (data: any) => {
        this.accountData = data.result;
        this.addEntriesTypeForm.patchValue({
          name: this.accountData.name,
          description: this.accountData.description,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addEntriesTypeModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات نوع الحساب:', err);
      },
    });
  }
  deleteEntriesType(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا نوع؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteEntriesTypes(id).subscribe({
          next: () => {
            this.loadAccounts();
            this.toastService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: 'تم حذف نوع بنجاح',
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
    this.addEntriesTypeForm.reset();
    this.isEditMode = false;
  }
}
