import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { InventoryService } from '../../../core/services/inventory.service';
import { FormArray, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { ExchangePermission } from '../../../core/models/inventory/exchangePermissions';
import { ExchangeRequest } from '../../../core/models/inventory/exchangeRequest';
import { Store } from '../../../core/models/system-settings/stores';
import { Department } from '../../../core/models/system-settings/departments';
import { Items } from '../../../core/models/system-settings/item';
import { forkJoin } from 'rxjs';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
import { todayDateValidator } from '../../../core/validators/today-validator';
import { ManufacturingService } from '../../../core/services/manufacturing.service';
declare var bootstrap: any;
@Component({
  selector: 'app-exchange-permissions',
  templateUrl: './exchange-permissions.component.html',
  styleUrl: './exchange-permissions.component.css',
  providers: [MessageService],
})
export class ExchangePermissionsComponent implements OnInit {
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
  currentExchangePermissionId!: number;
  isFilter: boolean = false;
  role = sessionStorage.getItem('role') || '';
  //
  exchangePermissions: ExchangePermission[] = [];
  approvedExchangeRequests: ExchangeRequest[] = [];
  stores: Store[] = [];
  jobDepartments: Department[] = [];
  targetOptions: any[] = [];
  allItems: any;

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  addPermissionForm!: FormGroup;
  //
  exchangePermissionData!: any;
  //filter
  filterexchangePermissions: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  selectedExchangePermission: any = null;
  //
  userRole: string | null = null;

  constructor(
    private inventoryService: InventoryService,
    private fb: FormBuilder,
    private sysService: SysSettingsService,
    private manufacturingService: ManufacturingService,
  ) {
    this.addPermissionForm = this.fb.group({
      permissionDate: [
        this.formatDateTimeLocal(new Date()),
        [Validators.required, todayDateValidator],
      ],
      storeId: [null, Validators.required],
      targetId: [null, Validators.required],
      type: [null, Validators.required],
      disbursementRequestId: [null, Validators.required],
      items: this.fb.array([this.createItemGroup()]),
      notes: [''],
    });
    this.addPermissionForm
      .get('disbursementRequestId')
      ?.valueChanges.subscribe((id) => {
        if (id) {
          this.inventoryService.getExchangeRequestById(id).subscribe((res) => {
            const data = res.result;
            console.log('Data:', data);
            let typeValue = '';
            if (data.type === 'StoreTransfer') {
              typeValue = 'Transfer';
            } else if (data.type === 'DepartmentTransfer') {
              typeValue = 'Department';
            } else if (data.type === 'Waste') {
              typeValue = 'Waste';
            } else if (data.type === 'Return') {
              typeValue = 'Return';
            }
            this.addPermissionForm.patchValue({
              type: typeValue,
              notes: data.notes,
            });
            this.updateTargetOptions(typeValue);
            this.addPermissionForm.patchValue({
              targetId: data.targetId || data.jobDepartmentId,
            });
            const itemsControl = this.items;
            itemsControl.clear();
            data.items.forEach((item: any) => {
              itemsControl.push(this.createItemGroup(item));
            });
          });
        }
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
    this.loadFormData();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }
  createItemGroup(item: any = null): FormGroup {
    const unitPriceValue = item?.priceAfterTax ?? 1;
    const quantityValue = item?.quantity ?? 1;
    const group = this.fb.group({
      itemId: [item?.itemId ?? null, Validators.required],
      unit: [item?.unit ?? '', Validators.required],
      quantity: [quantityValue, [Validators.required, Validators.min(1)]],
      unitPrice: [
        { value: unitPriceValue, disabled: true },
        Validators.required,
      ],
      totalPrice: [quantityValue * unitPriceValue, Validators.required],
      availableQuantity: [this.availableQuantity || 0],
    });
    group.get('quantity')?.valueChanges.subscribe((qty) => {
      const price = group.get('unitPrice')?.value || 0;
      group.get('totalPrice')?.setValue(qty * price, { emitEvent: false });
    });
    return group;
  }
  get items(): FormArray {
    return this.addPermissionForm.get('items') as FormArray;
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
  loadExchangePermissions() {
    this.inventoryService
      .getExchangePermissions(
        this.currentPage,
        this.pageSize,
        this.searchTerm,
        true,
      )
      .subscribe({
        next: (response: any) => {
          this.exchangePermissions = response.result.data;
          this.totalCount = response.result.totalCount;
          console.log('Exchange Permissions', this.exchangePermissions);
          if (!this.filtersInitialized) {
            const types = Array.from(
              new Set(
                this.exchangePermissions
                  .map((t: { type: any }) => t?.type)
                  .filter(Boolean),
              ),
            );
            const targetNames = Array.from(
              new Set(
                this.exchangePermissions
                  .map((t: { targetName: any }) => t?.targetName)
                  .filter(Boolean),
              ),
            );

            this.filtersConfig = [
              {
                key: 'type',
                type: 'select',
                label: 'نوع الصرف',
                options: types.map((s) => ({ name: s, value: s })),
              },
              {
                key: 'targetName',
                type: 'select',
                label: 'يصرف إلى',
                options: targetNames.map((p) => ({ name: p, value: p })),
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
  loadFormData() {
    forkJoin({
      approvedExchangeRequests:
        this.inventoryService.getApprovedExchangeRequest(1, 100, '', true),
      stores: this.sysService.getAllStores(''),
      jobDepartments: this.sysService.getDepartments(1, 100, ''),
      items: this.sysService.getAllItems(1, 100, ''),
    }).subscribe({
      next: (response: any) => {
        this.stores = response.stores.result.filter(
          (s: any) => s.isDeleted === false,
        );
        this.jobDepartments = response.jobDepartments.result.filter(
          (d: any) => d.isDeleted === false,
        );
        this.allItems = response.items.result.data.filter(
          (i: any) => i.isDeleted === false,
        );
        this.approvedExchangeRequests =
          response.approvedExchangeRequests.result.data.filter(
            (e: any) => e.isDeleted === false,
          );
        console.log('stores', this.stores);
        console.log('jobDepartments', this.jobDepartments);
        console.log('items', this.allItems);
        console.log('approvedExchangeRequests', this.approvedExchangeRequests);
      },
      error: (error) => {
        console.log(error);
      },
    });
  }
  trackByExchangePermission(index: number, item: ExchangePermission) {
    return item.id;
  }
  addExchangePermission() {
    if (this.addPermissionForm.invalid) {
      this.addPermissionForm.markAllAsTouched();
      return;
    }

    const formData = this.addPermissionForm.getRawValue();

    if (this.isEditMode && this.currentExchangePermissionId) {
      this.inventoryService
        .updateExchangePermission(this.currentExchangePermissionId, formData)
        .subscribe({
          next: () => this.loadExchangePermissions(),
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.inventoryService.addExchangePermission(formData).subscribe({
        next: (res: any) => {
          this.loadExchangePermissions();
          console.log(res);
          this.addPermissionForm.reset();
        },
        error: (err) => console.error('فشل الإضافة:', err),
      });
    }
  }
  permission!: any;
  editExchangePermission(id: number) {
    this.isEditMode = true;
    this.currentExchangePermissionId = id;

    this.inventoryService.getExchangePermissionById(id).subscribe({
      next: (data: any) => {
        this.permission = data.result;
        console.log('Permission:', this.permission);
        const permissionDate = this.permission.permissionDate;
        const formattedDate = permissionDate
          ? permissionDate.substring(0, 16)
          : null;
        this.addPermissionForm.patchValue({
          supplierId: this.permission.supplierId,
          disbursementRequestId: this.permission.disbursementRequestId,
          documentNumber: this.permission.documentNumber,
          permissionDate: formattedDate,
          notes: this.permission.notes,
          items: this.permission.items,
          storeId: this.permission.storeId,
          type: this.permission.type,
          targetId: this.permission.targetId,
          purchaseRequestId: this.permission.purchaseRequestId,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addPermissionModal')!,
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات إذن الصرف:', err);
      },
    });
  }
  deleteExchangePermission(id: number) {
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
        this.inventoryService.deleteExchangePermission(id).subscribe({
          next: () => {
            this.loadExchangePermissions();
          },
          error: (err) => {
            console.error('فشل حذف إذن الصرف:', err);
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
      text: 'هل أنت متأكد من إعادة إذن الصرف؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، إعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.inventoryService.deleteExchangePermission(id).subscribe({
          next: () => {
            this.loadExchangePermissions();
          },
          error: (err) => {
            console.error('فشل إعادة إذن الصرف:', err);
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
  getTypeName(type: string) {
    switch (type) {
      case 'Sales':
        return 'مبيعات';
      case 'Manufacturing':
        return 'تصنيع';
      case 'Return':
        return 'مرتجع مورد';
      case 'Transfer':
        return 'تحويل بين مخازن';
      case 'Waste':
        return 'تالف';
      case 'Department':
        return 'صرف أقسام';
      case 'ShortageFromStockCount':
        return ' عجز من جرد';

      default:
        return 'غير محدد';
    }
  }
  getAccountingGuidanceName(name: string) {
    switch (name) {
      case 'Stores':
        return 'المخازن';
      case 'Treasury':
        return 'الخزينة';
      case 'Banks':
        return 'البنوك';
      case 'Revenues':
        return 'الإيرادات';
      case 'Accrual':
        return 'الاستحقاق';
      case 'OpeningEntry':
        return 'قيد افتتاحي';
      case 'ClosingEntry':
        return 'قيد اقفال';
      default:
        return 'غير معروف';
    }
  }

  generateExchangePermissionPDFById(id: number) {
    this.inventoryService.getExchangePermissionById(id).subscribe({
      next: (res: any) => {
        this.exchangePermissionData = res.result;
        console.log(this.exchangePermissionData);
        setTimeout(() => {
          const element = document.getElementById(
            'printableExchangePermission',
          );
          if (!element) return;
          document.body.classList.add('print-mode');
          if (element) {
            const opt = {
              margin: 0,
              filename:
                'إذن_الصرف_رقم_ ' +
                this.exchangePermissionData.permissionNumber +
                '.pdf',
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
  // Pagination handlers
  search() {
    this.currentPage = 1;
    this.loadExchangePermissions();
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadExchangePermissions();
  }
  onPageChange(event: any) {
    this.currentPage = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadExchangePermissions();
  }
  get math() {
    return Math;
  }
  //
  updateTargetOptions(type: string) {
    if (type === 'Department') {
      this.targetOptions = this.jobDepartments;
    } else {
      this.targetOptions = this.stores;
    }
    // this.addPermissionForm.get('targetId')?.setValue(null);
  }
  availableQuantity: number = 0;
  itemIdForStoreBalance: number = 0;
  onStoreSelect() {
    this.fetchStoreBalanceForBOM(this.addPermissionForm.get('storeId')?.value);
  }
  fetchStoreBalanceForBOM(storeId: number) {
    this.items.controls.forEach((ctrl, index) => {
      const itemId = ctrl.get('itemId')?.value;

      this.manufacturingService
        .getItemStoreBalance(itemId, storeId)
        .subscribe((res) => {
          const available = res.result.availableQuantity;
          (this.items.at(index) as FormGroup).patchValue({
            availableQuantity: available,
          });

          console.log(`Item ${itemId} → availableQuantity = `, available);
        });
    });
  }

  resetForm() {
    this.addPermissionForm.reset();
  }

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterexchangePermissions = this.exchangePermissions.filter(
      (exchangePermission: any) => {
        let matches = true;

        if (filters['type']) {
          matches = matches && exchangePermission.type === filters['type'];
        }
        if (filters['targetName']) {
          matches =
            matches && exchangePermission.targetName === filters['targetName'];
        }

        return matches;
      },
    );
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
  openExchangePermissionDetails(permission: any) {
    this.selectedExchangePermission = permission;
    const modal = new bootstrap.Modal(
      document.getElementById('exchangePermissionDetailsModal'),
    );
    modal.show();
  }

  getDebitAccountName(): string {
    if (!this.exchangePermissionData?.dailyRestriction?.details) {
      return this.exchangePermissionData?.dailyRestriction?.to || '';
    }

    const debitDetail =
      this.exchangePermissionData.dailyRestriction.details.find(
        (d: any) => d.debit > 0,
      );
    return (
      debitDetail?.accountName ||
      this.exchangePermissionData?.dailyRestriction?.to ||
      ''
    );
  }

  getCreditAccountName(): string {
    if (!this.exchangePermissionData?.dailyRestriction?.details) {
      return this.exchangePermissionData?.dailyRestriction?.from || '';
    }

    const creditDetail =
      this.exchangePermissionData.dailyRestriction.details.find(
        (d: any) => d.credit > 0,
      );
    return (
      creditDetail?.accountName ||
      this.exchangePermissionData?.dailyRestriction?.from ||
      ''
    );
  }
}
