import { Component, Provider } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { Customers } from '../../../core/models/system-settings/customers';
import Swal from 'sweetalert2';
import { FinanceService } from '../../../core/services/finance.service';
declare var bootstrap: any;
@Component({
  selector: 'app-customers',
  templateUrl: './customers.component.html',
  styleUrl: './customers.component.css',
  providers: [MessageService],
})
export class CustomersComponent {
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
  currentCustomerId!: any;
  isFilter: boolean = false;
  //
  customers: any[] = [];
  customerAccounts!: any;
  accounts: any[] = [];
  // pagination state
  searchTerm: string = '';
  currentPage: number = 1;
  pageSize: number = 16;
  totalCount: number = 0;
  //
  addCustomerForm: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private service: SysSettingsService,
    private toastService: MessageService,
    private financialService: FinanceService,
    private messageService: MessageService
  ) {
    this.addCustomerForm = this.fb.group({
      name: [null, Validators.required],
      accountId: [null, Validators.required],
      address: [null, Validators.required],
      phoneNumber: [
        null,
        [Validators.required, Validators.pattern('^\\+?[0-9]{11}$')],
      ],
      taxNumber: [
        null,
        [Validators.required, Validators.pattern('^[0-9]{9}$')],
      ],

      commercialRegistration: ['', [Validators.pattern('^[0-9]{5}$')]],
      paymentType: ['Cash', Validators.required],
      creditLimit: ['', Validators.required],
      email: ['', Validators.email],
    });
  }
  ngOnInit(): void {
    this.loadCustomers();
    this.getCustomersAccs();
    this.userRole = sessionStorage.getItem('role');
  }
  // CRUD
  loadCustomers() {
    this.service
      .getCustomers(this.currentPage, this.pageSize, this.searchTerm, true)
      .subscribe((res) => {
        this.customers = res.result.data ?? [];
        this.totalCount = res.result.totalCount;
        console.log(this.customers);
      });
  }
  trackByCustomer(index: number, customer: any): number {
    return customer.id;
  }
  addCustomer() {
    if (this.addCustomerForm.invalid) {
      this.addCustomerForm.markAllAsTouched();
      return;
    }

    const formData = this.addCustomerForm.value;

    if (this.isEditMode && this.currentCustomerId) {
      this.service.updateCustomer(this.currentCustomerId, formData).subscribe({
        next: () => {
          this.loadCustomers();
          this.addCustomerForm.reset();
          this.isEditMode = false;
          this.currentCustomerId = null;
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل المخزن بنجاح',
          });
        },
        error: (err) => {
          console.error('فشل التعديل:', err);
        },
      });
    } else {
      this.service.addCustomer(formData).subscribe({
        next: () => {
          this.loadCustomers();
          this.addCustomerForm.reset();
          this.toastService.add({
            severity: 'success',
            summary: 'تم الإضافة بنجاح',
          });
          setTimeout(() => {
            const modalElement = document.getElementById('addCustomerModal');
            if (modalElement) {
              const modalInstance = bootstrap.Modal.getInstance(modalElement);
              modalInstance?.hide();
            }
            this.resetFormOnClose();
          }, 1000);
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.toastService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
          });
        },
      });
    }
  }
  customerData!: any;
  editCustomer(id: number) {
    this.isEditMode = true;
    this.currentCustomerId = id;

    this.service.getCustomerById(id).subscribe({
      next: (data: any) => {
        console.log(data);
        this.customerData = data.result;
        console.log(this.customerData);
        this.addCustomerForm.patchValue(this.customerData);
        const modal = new bootstrap.Modal(
          document.getElementById('addCustomerModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات العميل:', err);
      },
    });
  }

  openAddCustomerModal() {
    this.addCustomerForm.reset({
      name: '',
      accountId: null,
      address: '',
      phoneNumber: '',
      taxNumber: '',
      commercialRegistration: '',
      paymentType: 'Cash',
      creditLimit: 0,
      email: '',
    });
    this.addCustomerForm.markAsPristine();
    this.addCustomerForm.markAsUntouched();
    this.isEditMode = false;
    this.currentCustomerId = null;

    const modal = new bootstrap.Modal(
      document.getElementById('addCustomerModal')!
    );
    modal.show();
  }
  deleteCustomer(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف هذا العميل؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم , حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteCustomer(id).subscribe({
          next: (res: any) => {
            this.loadCustomers();
            this.toastService.add({
              severity: 'success',
              summary: 'تم حذف العميل بنجاح',
              detail: res?.message || 'تم حذف العميل بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: err?.userMessage || 'حدث خطأ أثناء عملية الحذف',
            });
          },
        });
      }
    });
  }

  restoreCustomer(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من استعادة هذا العميل؟',
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم , استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.service.deleteCustomer(id).subscribe({
          next: (res: any) => {
            this.loadCustomers();
            console.log('تم الاستعادة بنجاح:', res);
            this.toastService.add({
              severity: 'success',
              summary: 'تم استعادة العميل بنجاح',
              // detail: res?.message || 'تم استعادة المورد بنجاح',
              detail: 'تم استعادة العميل بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الاستعادة:', err);
            this.toastService.add({
              severity: 'error',
              summary: 'فشل الاستعادة',
              detail: err?.userMessage || 'حدث خطأ أثناء عملية الاستعادة',
            });
          },
        });
      }
    });
  }

  // Paginatoin helpers
  search() {
    this.loadCustomers();
  }
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadCustomers();
  }
  //
  resetFormOnClose() {
    this.addCustomerForm.reset({
      name: '',
      accountId: null,
      address: '',
      phoneNumber: '',
      taxNumber: '',
      commercialRegistration: '',
      paymentType: 'Cash',
      creditLimit: 0,
      email: '',
    });
    this.addCustomerForm.markAsPristine();
    this.addCustomerForm.markAsUntouched();
    this.isEditMode = false;
    this.currentCustomerId = null;
  }
  getCustomersAccs() {
    this.financialService.getAllAccounts().subscribe({
      next: (data: any) => {
        const allAccounts = data?.result || [];
        this.customerAccounts = allAccounts.filter(
          (acc: any) => acc.parentAccountName === 'العملاء'
        );
        console.log('Customer Accounts:', this.customerAccounts);
      },
      error: (err) => {
        console.error('Failed to load customer accounts:', err);
      },
    });
  }
}
