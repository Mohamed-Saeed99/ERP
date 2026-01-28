import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
import { SysSettingsService } from '../../../../core/services/sys-settings.service';
import { FinanceService } from '../../../../core/services/finance.service';
declare var bootstrap: any;

@Component({
  selector: 'app-taxes',
  templateUrl: './taxes.component.html',
  styleUrl: './taxes.component.css',
  providers: [MessageService],
})
export class TaxesComponent {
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
  currentTaxId!: any;
  taxData!: any;
  isFilter: boolean = false;
  //
  taxes!: any;
  accounts!: any;
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  addTaxForm!: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private service: SysSettingsService,
    private toastService: MessageService,
    private financeService: FinanceService
  ) {
    this.addTaxForm = this.fb.group({
      accountId: [null, Validators.required],
      name: ['', Validators.required],
      percentage: ['', Validators.required],
    });
  }
  ngOnInit(): void {
    this.loadTaxes();
    this.loadAccounts();
    this.userRole = sessionStorage.getItem('role');
  }
  // CRUD
  loadTaxes() {
    this.service
      .getTaxes(this.currentPage, this.pageSize, this.searchTerm, true)
      .subscribe((res) => {
        this.taxes = res.result.data;
        this.totalCount = res.totalCount;
        console.log(this.taxes);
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
  trackByTax(index: number, tax: any): number {
    return tax.id;
  }
  addTax() {
    if (this.addTaxForm.invalid) {
      this.addTaxForm.markAllAsTouched();
      return;
    }

    const formData = this.addTaxForm.value;

    if (this.isEditMode && this.currentTaxId !== null) {
      this.service.updateTax(this.currentTaxId, formData).subscribe({
        next: () => {
          this.loadTaxes();
          this.toastService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل الضريبة بنجاح',
          });
          setTimeout(() => {
            const modalElement = document.getElementById('addTaxModal');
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
            detail: 'فشل تعديل الضريبة',
          });
        },
      });
    } else {
      this.service.addTax(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          console.log(this.addTaxForm.value);
          if (res.isSuccess == true) {
            this.toastService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة الضريبة بنجاح',
            });
            this.addTaxForm.reset();
          } else {
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة الضريبة',
            });
          }
          this.loadTaxes();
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
            detail: 'فشل إضافة الضريبة',
          });
        },
      });
    }
  }
  editTax(id: number) {
    this.isEditMode = true;
    this.currentTaxId = id;
    this.service.getTaxById(id).subscribe({
      next: (data: any) => {
        this.taxData = data.result;
        this.addTaxForm.patchValue({
          accountId: this.taxData.accountId,
          name: this.taxData.name,
          percentage: this.taxData.percentage,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addTaxModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الضريبة:', err);
      },
    });
  }
  deleteTax(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذه الضريبة ',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteTax(id).subscribe({
          next: () => {
            this.loadTaxes();
            this.toastService.add({
              severity: 'success',
              summary: 'تم الحذف بنجاح',
              detail: 'تم حذف الضريبة بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: 'فشل حذف الضريبة',
            });
          },
        });
      }
    });
  }
  // Paginatoin helpers
  search() {
    this.loadTaxes();
  }
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadTaxes();
  }
  //
  resetForm() {
    this.addTaxForm.reset();
    this.isEditMode = false;
  }
}
