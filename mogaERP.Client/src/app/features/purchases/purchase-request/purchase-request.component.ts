import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import { forkJoin } from 'rxjs';
import Swal from 'sweetalert2';
import { PurchaseRequest } from '../../../core/models/purchase/purchase-request';
import { Items } from '../../../core/models/system-settings/item';
import { ItemsUnits } from '../../../core/models/system-settings/itemUnits';
import { MainGroups } from '../../../core/models/system-settings/maingroup';
import { Store } from '../../../core/models/system-settings/stores';
import { PurchaseService } from '../../../core/services/purchase.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { MessageService } from 'primeng/api';
import html2pdf from 'html2pdf.js';
import { todayDateValidator } from '../../../core/validators/today-validator';
declare var bootstrap: any;
@Component({
  selector: 'app-purchase-request',
  templateUrl: './purchase-request.component.html',
  styleUrl: './purchase-request.component.css',
  providers: [MessageService],
})
export class PurchaseRequestComponent {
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
  isFilter: boolean = false;
  //
  purchaseRequests: PurchaseRequest[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  stores: Store[] = [];
  allItems: Items[] = [];
  groups: MainGroups[] = [];
  units: ItemsUnits[] = [];
  //
  purchaseRequestForm: FormGroup;
  itemForm: FormGroup;
  //
  purNumber: string = '';
  selectedRequest: any = null;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private purchaseService: PurchaseService,
    private systemSettingsService: SysSettingsService,
    private messageService: MessageService
  ) {
    this.userName = sessionStorage.getItem('fullName') || '';
    this.purchaseRequestForm = this.fb.group({
      requestDate: [
        this.formatDateTimeLocal(new Date()),
        [Validators.required, todayDateValidator],
      ],
      purpose: [''],
      storeId: [null, Validators.required],
      notes: [''],
      items: this.fb.array([this.createItemGroup()]),
    });

    this.itemForm = this.fb.group({
      nameAr: ['', Validators.required],
      nameEn: ['', Validators.required],
      unitId: [null, Validators.required],
      groupId: [null, Validators.required],
      orderLimit: [0],
      cost: [0],
      openingBalance: [0],
      salesTax: [0],
      price: [0],
      hasBarcode: [true],
      typeId: ['1'],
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

  ngOnInit(): void {
    this.loadPurchaseRequests();
    this.loadInitialData();
    this.userRole = sessionStorage.getItem('role');
  }
  //
  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      quantity: [0, [Validators.required, Validators.min(1)]],
      notes: [''],
    });
  }

  get items(): FormArray {
    return this.purchaseRequestForm.get('items') as FormArray;
  }

  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }
  //
  trackByRequest(index: number, order: any): number {
    return order.id;
  }

  getStatusName(type: string): string {
    const map: { [key: string]: string } = {
      Approved: 'تمت الموافقة',
      Pending: 'قيد الانتظار',
      Rejected: 'مرفوض',
    };
    return map[type] || type;
  }
  getStatusDotClass(status: string): string {
    switch (status) {
      case 'Approved':
        return 'bg-success';
      case 'Pending':
        return 'bg-warning';
      case 'Rejected':
        return 'bg-danger';
      default:
        return 'bg-secondary';
    }
  }
  getItemName(itemId: number | string): string {
    const item = this.allItems?.find((i) => i.id == itemId);
    return item ? item.name : '—';
  }
  getStoreName(storeId: number | string): string {
    const store = this.stores?.find((s) => s.id == storeId);
    return store ? store.name : '—';
  }
  get math() {
    return Math;
  }

  //
  loadPurchaseRequests() {
    this.purchaseService
      .getPurchaseRequests(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe((res) => {
        this.purchaseRequests = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log(res);

        console.log('Purchase Requests:', this.purchaseRequests);
      });
  }

  loadInitialData() {
    forkJoin({
      items: this.systemSettingsService.getAllItems(1, 100, '', true),
      units: this.systemSettingsService.getAllItemsUnits(1, 100, '', true),
      stores: this.systemSettingsService.getAllStores(''),
      groups: this.systemSettingsService.getAllItemsGroups(),
    }).subscribe(({ items, units, stores, groups }) => {
      this.allItems = items.result.data.filter(
        (i: any) => i.isDeleted === false
      );
      this.units = units.result.filter((i: any) => !i.isDeleted);
      this.stores = stores.result.filter((i: any) => !i.isDeleted);
      this.groups = groups.result.filter((i: any) => !i.isDeleted);
      console.log('All Items:', this.allItems);
      console.log('All Units:', this.units);
      console.log('All Stores:', this.stores);
      console.log('All Groups:', this.groups);
    });
  }

  // pagination handlers

  goToPage(page: number) {
    this.currentPage = page;
    this.loadPurchaseRequests();
  }

  search() {
    this.currentPage = 1;
    this.loadPurchaseRequests();
  }
  resetSearch() {
    this.searchTerm = '';
    this.loadPurchaseRequests();
  }
  //
  currentPurchaseRequestId: number | null = null;
  request: any | null = null;
  addPurchaseRequest() {
    if (this.purchaseRequestForm.invalid) {
      this.purchaseRequestForm.markAllAsTouched();
      return;
    }

    const formData = this.purchaseRequestForm.value;

    if (this.isEditMode && this.currentPurchaseRequestId) {
      this.purchaseService
        .updatePurchaseRequest(this.currentPurchaseRequestId, formData)
        .subscribe({
          next: (res: any) => {
            if (res.isSuccess === true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              setTimeout(() => {
                const modalElement = document.getElementById(
                  'addPurchaseRequestModal'
                );
                if (modalElement) {
                  const modalInstance =
                    bootstrap.Modal.getInstance(modalElement);
                  modalInstance?.hide();
                }
                this.resetForm();
              }, 1000);
              this.loadPurchaseRequests();
              console.log(res);
              this.currentPurchaseRequestId = null;
              this.isEditMode = false;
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
            this.messageService.add({
              severity: 'error',
              summary: 'فشل التعديل',
              detail: `${err.message}`,
            });
          },
        });
    } else {
      this.purchaseService.addPurchaseRequest(formData).subscribe({
        next: (res: any) => {
          this.purNumber = res.results;
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            this.purchaseRequestForm.get('purpose')?.setValue('');
            this.purchaseRequestForm
              .get('requestDate')
              ?.setValue(new Date().toISOString().substring(0, 10));
            this.purchaseRequestForm.get('storeId')?.setValue('');
            this.purchaseRequestForm.get('notes')?.setValue('');
            this.purchaseRequestForm.get('items')?.reset();
            console.log(res);
            this.loadPurchaseRequests();
            this.generatePurchaseRequestPDFById(res.results);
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
          this.messageService.add({
            severity: 'error',
            summary: 'فشل الإضافة',
            detail: `${err.message}`,
          });
        },
      });
    }
  }
  editPurchaseRequest(id: number) {
    this.isEditMode = true;
    this.currentPurchaseRequestId = id;

    this.purchaseService.getPurchaseRequestById(id).subscribe({
      next: (res: any) => {
        this.request = res.result;
        console.log(this.request);
        this.items.clear();
        this.request.items.forEach((item: any) => {
          const itemGroup = this.createItemGroup();
          itemGroup.patchValue({
            itemId: item.itemId,
            quantity: item.quantity,
            notes: item.notes,
          });
          this.items.push(itemGroup);
        });
        this.purchaseRequestForm.patchValue({
          requestDate: this.request.requestDate,
          purpose: this.request.purpose,
          storeId: this.request.storeId,
          notes: this.request.notes,
        });
        const modal = new bootstrap.Modal(
          document.getElementById('addPurchaseRequestModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الشراء:', err);
      },
    });
  }
  deletePurchaseRequest(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف طلب الشراء؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.purchaseService.deletePurchaseRequest(id).subscribe({
          next: (res: any) => {
            this.loadPurchaseRequests();
            if (res.success) {
              this.messageService.add({
                severity: 'success',
                summary: 'عملية ناجحة',
                detail: 'تم حذف طلب الشراء بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: `${res.message}`,
              });
            }
          },
          error: (err) => {
            console.error('فشل حذف طلب الشراء:', err);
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
  restorePurchaseRequest(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من استرجاع طلب الشراء؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استرجاع',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.purchaseService.deletePurchaseRequest(id).subscribe({
          next: () => {
            this.loadPurchaseRequests();
            this.messageService.add({
              severity: 'success',
              summary: 'عملية ناجحة',
              detail: 'تم استرجاع طلب الشراء بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل استرجاع طلب الشراء:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الاسترجاع',
              detail: `${err.message}`,
            });
          },
        });
      }
    });
  }
  requestData: any;
  generatePurchaseRequestPDFById(id: number) {
    this.purchaseService.getPurchaseRequestById(id).subscribe({
      next: (res: any) => {
        this.requestData = res.result;

        setTimeout(() => {
          const element = document.getElementById('rePrintablePurchaseRequest');
          if (!element) return;

          element.classList.remove('d-none');
          document.body.classList.add('print-mode');

          const opt = {
            margin: 0.3,
            filename: `${this.requestData.requestNumber}.pdf`,
            image: { type: 'jpeg' as const, quality: 0.98 },
            html2canvas: { scale: 2, useCORS: true },
            jsPDF: {
              unit: 'in',
              format: 'a4',
              orientation: 'portrait' as const,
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
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الشراء:', err);
      },
    });
  }

  approvePurchaseRequest(id: number) {
    this.purchaseService.approvePurchaseRequest(id, 'Approved').subscribe({
      next: () => {
        this.loadPurchaseRequests();
      },
      error: (err) => {
        console.error('فشل الموافقة على طلب الشراء:', err);
      },
    });
  }
  // addItem() {}
  resetForm() {
    this.purchaseRequestForm.reset();
    this.isEditMode = false;
    this.currentPurchaseRequestId = null;
  }

  openPurchaseRequestDetails(order: any) {
    this.selectedRequest = order;

    const modal = new bootstrap.Modal(
      document.getElementById('purchaseRequestDetailsModal')
    );
    modal.show();
  }
}
