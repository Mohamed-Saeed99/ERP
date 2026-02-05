import { Component, EventEmitter, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import { InventoryService } from '../../../core/services/inventory.service';
import { MessageService } from 'primeng/api';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import Swal from 'sweetalert2';
import { ExchangeRequest } from '../../../core/models/inventory/exchangeRequest';
import html2pdf from 'html2pdf.js';
import { forkJoin } from 'rxjs';
import { todayDateValidator } from '../../../core/validators/today-validator';
declare var bootstrap: any;
@Component({
  selector: 'app-exchange-request',
  templateUrl: './exchange-request.component.html',
  styleUrl: './exchange-request.component.css',
  providers: [MessageService],
})
export class ExchangeRequestComponent {
  userName: string = sessionStorage.getItem('userName') || '';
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
  currentExchangePermissionId!: number;
  //
  exchangeRequests: ExchangeRequest[] = [];
  allItems: any[] = [];
  jobDeps: any[] = [];
  stores: any[] = [];
  targetList: any[] = [];
  // pagination state
  pageSize: number = 16;
  totalCount: number = 0;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  exchangePermissionForm!: FormGroup;
  //
  savedExchangeRequest!: any;
  role = sessionStorage.getItem('role') || '';
  //filter
  filterexchangeRequests: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  selectedExchangeRequest: any = null;
  //
  userRole: string | null = null;

  constructor(
    private inventoryService: InventoryService,
    private fb: FormBuilder,
    private sysService: SysSettingsService,
    private messageService: MessageService,
  ) {
    this.exchangePermissionForm = this.fb.group({
      date: [
        this.formatDateTimeLocal(new Date()),
        [Validators.required, todayDateValidator],
      ],
      type: [null, Validators.required],
      targetId: ['', Validators.required],
      items: this.fb.array([this.createItemGroup()]),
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
    this.loadExchangeRequests();
    this.loadAllItems();
    this.loadTargetList();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
    this.exchangePermissionForm.get('type')?.valueChanges.subscribe((value) => {
      this.updateTargetList(value);
    });

    const initialType = this.exchangePermissionForm.get('type')?.value;
    this.updateTargetList(initialType);
  }

  updateTargetList(type: string) {
    if (type === 'StoreTransfer') {
      this.targetList = this.stores;
    } else if (type === 'DepartmentTransfer') {
      this.targetList = this.jobDeps;
    } else {
      this.targetList = [];
    }
    this.exchangePermissionForm.get('targetId')?.reset();
  }
  createItemGroup(): FormGroup {
    return this.fb.group({
      itemId: [null, Validators.required],
      quantity: [1, [Validators.required, Validators.min(1)]],
    });
  }
  get items(): FormArray {
    return this.exchangePermissionForm.get('items') as FormArray;
  }
  addItemRow() {
    this.items.push(this.createItemGroup());
  }

  removeItemRow(index: number) {
    if (this.items.length > 1) {
      this.items.removeAt(index);
    }
  }
  // CRUD
  loadExchangeRequests() {
    this.inventoryService
      .getExchangeRequest(
        this.currentPage,
        this.pageSize,
        this.searchTerm,
        true,
      )
      .subscribe({
        next: (response: any) => {
          this.exchangeRequests = response.result.data;
          this.totalCount = response.result.totalCount;
          console.log(this.exchangeRequests);
          console.log('Response', response);
          if (!this.filtersInitialized) {
            const jobDepartmentNames = Array.from(
              new Set(
                this.exchangeRequests
                  .map((t: { jobDepartmentName: any }) => t?.jobDepartmentName)
                  .filter(Boolean),
              ),
            );
            const statuses = Array.from(
              new Set(
                this.exchangeRequests
                  .map((t: { status: any }) => t?.status)
                  .filter(Boolean),
              ),
            );

            this.filtersConfig = [
              {
                key: 'jobDepartmentName',
                type: 'select',
                label: 'جهة الطلب',
                options: jobDepartmentNames.map((s) => ({ name: s, value: s })),
              },
              {
                key: 'status',
                type: 'select',
                label: 'الحالة',
                options: statuses.map((p) => ({
                  name:
                    p === 'Pending'
                      ? 'قيد الانتظار'
                      : p === 'Approved'
                        ? ' تمت الموافقة'
                        : p,
                  value: p,
                })),
              },
            ];

            this.filtersConfig.forEach((f) => {
              if (!this.filterForm.contains(f.key)) {
                this.filterForm.addControl(f.key, this.fb.control(''));
              }
            });

            this.filtersInitialized = true;
          }
        },
        error: (error) => {
          console.log(error);
        },
      });
  }
  loadAllItems() {
    this.sysService.getAllItems(1, 100, '').subscribe({
      next: (response: any) => {
        this.allItems = response.result.data.filter(
          (i: any) => i.isDeleted === false,
        );
        console.log(this.allItems);
      },
      error: (error) => {
        console.log(error);
      },
    });
  }
  loadTargetList() {
    forkJoin([
      this.sysService.getDepartments(1, 100, ''),
      this.sysService.getAllStores(''),
    ]).subscribe(([deps, stores]) => {
      this.jobDeps = deps.result.filter((i: any) => !i.isDeleted);
      this.stores = stores.result.filter((i: any) => !i.isDeleted);
      const initialType = this.exchangePermissionForm.get('type')?.value;
      this.updateTargetList(initialType);
    });
  }
  trackByExchangePermission(index: number, item: ExchangeRequest) {
    return item.id;
  }
  savedExchangePermissionData!: any;
  addExchangePermission() {
    if (this.exchangePermissionForm.invalid) {
      this.exchangePermissionForm.markAllAsTouched();
      this.messageService.add({
        severity: 'error',
        summary: 'خطأ',
        detail: 'الرجاء التحقق من البيانات المدخلة',
      });
      console.log('Form is invalid');
      return;
    }
    const formData = this.exchangePermissionForm.value;
    const enrichedItems = formData.items.map((item: any) => {
      const fullItem = this.allItems.find((i: any) => i.id === item.itemId);
      return {
        ...item,
        itemNameAr: fullItem?.nameAr || '---',
        itemName: fullItem?.nameEn || '---',
      };
    });

    const enrichedData = {
      ...formData,
      items: enrichedItems,
    };

    if (this.isEditMode && this.currentExchangePermissionId) {
      this.inventoryService
        .updateExchangeRequest(this.currentExchangePermissionId, formData)
        .subscribe({
          next: () => {
            this.loadExchangeRequests();
            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل',
              detail: 'تم تعديل طلب الصرف بنجاح',
            });
          },
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.inventoryService.addExchangeRequest(formData).subscribe({
        next: (res: any) => {
          this.loadExchangeRequests();
          this.savedExchangePermissionData = enrichedData;
          console.log(
            'Data ready for printing:',
            this.savedExchangePermissionData,
          );
          // this.printExchangePermissionForm();
          this.exchangePermissionForm.reset();
          this.messageService.add({
            severity: 'success',
            summary: 'تم الإضافة',
            detail: 'تم إضافة طلب الصرف بنجاح',
          });
        },
        error: (err) => console.error('فشل الإضافة:', err),
      });
    }
  }
  issueRequest!: any;
  editExchangePermission(id: number) {
    this.isEditMode = true;
    this.currentExchangePermissionId = id;

    this.inventoryService.getExchangeRequestById(id).subscribe({
      next: (data: any) => {
        this.issueRequest = data.result;
        console.log(this.issueRequest);
        const itemsFormArray = this.exchangePermissionForm.get(
          'items',
        ) as FormArray;
        itemsFormArray.clear();
        this.issueRequest.items.forEach((item: any) => {
          itemsFormArray.push(
            this.fb.group({
              itemId: [item.itemId],
              quantity: [item.quantity],
              notes: [item.notes || ''],
            }),
          );
        });

        this.exchangePermissionForm.patchValue({
          date: this.issueRequest.date,
          notes: this.issueRequest.notes,
          type: this.issueRequest.type,
          targetId: this.issueRequest.targetId,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addExchangePermissionModal')!,
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الصرف:', err);
      },
    });
  }

  deleteExchangePermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف طلب الصرف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.inventoryService.deleteExchangeRequest(id).subscribe({
          next: () => {
            this.loadExchangeRequests();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: 'تم حذف طلب الصرف بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل حذف طلب الصرف:', err);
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
  restoreExchangePermission(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من إعادة طلب الصرف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، إعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.inventoryService.deleteExchangeRequest(id).subscribe({
          next: () => {
            this.loadExchangeRequests();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإعادة',
              detail: 'تم إعادة طلب الصرف بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل إعادة طلب الصرف:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإعادة',
              detail: 'فشل إعادة طلب الصرف',
            });
          },
        });
      }
    });
  }
  //

  getStatusName(type: string): string {
    const map: { [key: string]: string } = {
      Approved: 'تمت الموافقة',
      Pending: 'قيد الانتظار',
      Rejected: 'مرفوض',
    };
    return map[type] || type;
  }
  // getStatusColor(type: string): string {
  //   const map: { [key: string]: string } = {
  //     Approved: '#198654',
  //     Pending: '#FFA500',
  //     Rejected: '#dc3545'
  //   };
  //   return map[type] || '#000000';
  // }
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
  checkTypeBeforeSelect() {
    const type = this.exchangePermissionForm.get('type')?.value;
    if (!type) {
      this.messageService.add({
        severity: 'warn',
        summary: 'تنبيه',
        detail: 'الرجاء اختيار نوع الطلب أولاً',
      });
    }
  }
  generateExchangeRequestPDFById(id: number) {
    this.inventoryService.getExchangeRequestById(id).subscribe({
      next: (res: any) => {
        this.savedExchangeRequest = res.result;
        console.log(this.savedExchangeRequest);
        setTimeout(() => {
          const element = document.getElementById('printableExchangeRequest');
          if (!element) return;
          document.body.classList.add('print-mode');
          if (element) {
            const opt = {
              margin: 0,
              filename:
                'طلب_الصرف_رقم_ ' + this.savedExchangeRequest.number + '.pdf',
              image: { type: 'jpeg' as const, quality: 0.98 },
              html2canvas: { scale: 2 },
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
          }
        }, 500);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات طلب الصرف:', err);
      },
    });
  }
  approveExchangeRequest(id: number, status: string) {
    this.inventoryService.approveExchangeRequest(id, status).subscribe({
      next: () => {
        this.loadExchangeRequests();
      },
      error: (err) => {
        console.error('فشل الموافقة على طلب الصرف:', err);
      },
    });
  }
  // Pagination handlers
  search() {
    this.currentPage = 1;
    this.loadExchangeRequests();
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadExchangeRequests();
  }
  onPageChange(event: any) {
    this.currentPage = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadExchangeRequests();
  }
  get math() {
    return Math;
  }
  //
  resetForm() {
    this.exchangePermissionForm.reset();
    this.items.clear();
    this.addItemRow();
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterexchangeRequests = this.exchangeRequests.filter(
      (exchangeRequest: any) => {
        let matches = true;

        if (filters['jobDepartmentName']) {
          matches =
            matches &&
            exchangeRequest.jobDepartmentName === filters['jobDepartmentName'];
        }
        if (filters['status']) {
          matches = matches && exchangeRequest.status === filters['status'];
        }

        return matches;
      },
    );
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
  openExchangeRequestDetails(request: any) {
    this.selectedExchangeRequest = request;
    const modal = new bootstrap.Modal(
      document.getElementById('exchangeRequestDetailsModal'),
    );
    modal.show();
  }
}
