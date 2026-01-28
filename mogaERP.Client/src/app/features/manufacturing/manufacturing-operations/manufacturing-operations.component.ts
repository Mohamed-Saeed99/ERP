import { Component } from '@angular/core';
import { MessageService } from 'primeng/api';
import { ManufacturingService } from '../../../core/services/manufacturing.service';
import { FormBuilder, FormGroup } from '@angular/forms';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
declare var bootstrap: any;
@Component({
  selector: 'app-manufacturing-operations',
  templateUrl: './manufacturing-operations.component.html',
  styleUrl: './manufacturing-operations.component.css',
  providers: [MessageService],
})
export class ManufacturingOperationsComponent {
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
  operations!: any;
  stores!: any;
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  completeOperationForm!: FormGroup;
  lastOperation: boolean = false;
  currentOrderId!: number;
  currentOperationId!: number;
  //
  userRole: string | null = null;
  constructor(
    private manufacturingService: ManufacturingService,
    private sysSettingsService: SysSettingsService,
    private toastService: MessageService,
    private fb: FormBuilder
  ) { }
  ngOnInit(): void {
    this.loadOperations();
    this.loadStores();
    this.userRole = sessionStorage.getItem('role');
    this.completeOperationForm = this.fb.group({
      finalStoreId: [0],
      actualQuantity: [0],
    });
  }
  loadOperations() {
    this.manufacturingService
      .getAllOperations(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe({
        next: (res) => {
          this.operations = res.data;
          this.totalCount = res.totalCount;
          console.log('operations', this.operations);
        },
        error: (err) => {
          console.log(err);
        },
      });
  }
  loadStores() {
    this.sysSettingsService.getAllStores('').subscribe({
      next: (res) => {
        this.stores = res.result;
        console.log('stores', this.stores);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  trackByOperation(index: number, operation: any): number {
    return operation.id;
  }
  search() {
    this.loadOperations();
  }

  openCompleteOperation(
    orderId: number,
    operationId: number,
    nextOperationName: string | null
  ) {
    const isLastOperation = nextOperationName === null;

    if (isLastOperation) {
      this.currentOrderId = orderId;
      this.currentOperationId = operationId;

      const modalEl = document.getElementById('completeOperationModal');
      if (modalEl) {
        const modal = new bootstrap.Modal(modalEl, {
          backdrop: 'static',
          keyboard: false,
        });
        modal.show();
      }
    } else {
      this.completeOperation(orderId, operationId);
    }
  }

  completeOperation(orderId: number, operationId: number) {
    this.manufacturingService
      .completeOperation(orderId, operationId, null)
      .subscribe({
        next: () => {
          this.loadOperations();
          this.toastService.add({
            severity: 'success',
            summary: 'تم الإضافة بنجاح',
            detail: 'تمت العملية الحالية',
          });
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
  }

  submitCompleteOperation() {
    if (this.completeOperationForm.invalid) return;

    this.manufacturingService
      .completeOperation(
        this.currentOrderId,
        this.currentOperationId,
        this.completeOperationForm.value
      )
      .subscribe({
        next: () => {
          const modalEl = document.getElementById('completeOperationModal');
          const modal = bootstrap.Modal.getInstance(modalEl!);
          modal?.hide();

          this.completeOperationForm.reset();
          this.loadOperations();

          this.toastService.add({
            severity: 'success',
            summary: 'تم الإضافة بنجاح',
            detail: 'تمت العملية الأخيرة بنجاح',
          });
        },
        error: (err) => console.error('فشل الإضافة:', err),
      });
  }
  selectedOrder: any | null = null;
  operationSteps: any[] = [];
  activeStepIndex: number = 0;
  openOrderDetails(order: any) {
    this.selectedOrder = order;

    const ops = order.operations || [];

    this.operationSteps = ops.map((o: any) => {
      return {
        label: o.operationName,
        styleClass:
          o.status === 'Completed'
            ? 'step-completed'
            : o.status === 'InProgress'
              ? 'step-active'
              : '',
      };
    });

    this.activeStepIndex = ops.findIndex((o: any) => o.status === 'InProgress');

    const modal = new bootstrap.Modal(
      document.getElementById('orderDetailsModal')!
    );
    modal.show();
  }

  getActualHours(op: any): number {
    if (!op.startedAt) return 0;
    const start = new Date(op.startedAt).getTime();
    const end = op.endedAt ? new Date(op.endedAt).getTime() : Date.now();
    return (end - start) / 1000 / 3600;
  }

  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadOperations();
  }
  getManufacturingStatus(status: string): string {
    switch (status) {
      case 'Completed':
        return 'تم تسليم المنتج';
      case 'InProgress':
        return 'قيد التنفيذ';
      case 'Cancelled':
        return 'تم الالغاء';
      default:
        return 'غير معروف';
    }
  }
  getOperationStatus(op: any): { text: string; class: string } {
    switch (op.status) {
      case 'Completed':
        return { text: 'تم الانتهاء', class: 'text-success fw-bold' };
      case 'InProgress':
        return { text: 'قيد التنفيذ', class: 'text-primary fw-bold' };
      case 'Pending':
        return { text: 'قيد الانتظار', class: 'text-warning fw-bold' };
      case 'Cancelled':
        return { text: 'تم الالغاء', class: 'text-danger fw-bold' };
      default:
        return { text: 'غير معروف', class: 'text-secondary' };
    }
  }
  getProgressClass(progress: number): string {
    if (progress >= 80) return 'text-success';
    if (progress >= 50) return 'text-warning';
    if (progress >= 20) return 'text-danger';
    return 'text-danger';
  }
}
