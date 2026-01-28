import { Component, OnInit } from '@angular/core';
import {
  animate,
  state,
  style,
  transition,
  trigger,
} from '@angular/animations';
import { FinanceService } from '../../../../core/services/finance.service';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { CostCenters } from '../../../../core/models/fin-tree/cost-center/costCenter';
import html2pdf from 'html2pdf.js';
import Swal from 'sweetalert2';
declare var bootstrap: any;
@Component({
  selector: 'app-cost-center',
  templateUrl: './cost-center.component.html',
  styleUrl: './cost-center.component.css',
  animations: [
    trigger('slideToggle', [
      state('collapsed', style({ height: '0px', opacity: 0, padding: '0px' })),
      state('expanded', style({ height: '*', opacity: 1, padding: '*' })),
      transition('collapsed <=> expanded', animate('300ms ease')),
    ]),
  ],
  providers: [MessageService],
})
export class CostCenterComponent implements OnInit {
  //
  allExpanded: boolean = false;
  //
  hierarchicalCostCenters: CostCenters[] = [];
  costCenters: CostCenters[] = [];
  searchText: string = '';
  isEditMode: boolean = false;
  costCenterForm!: FormGroup;
  //
  currentCostCenterId: number | null = null;
  costCenterData: any;
  selectedParent: any;
  //
  userRole: string | null = null;
  constructor(
    private financeService: FinanceService,
    private messageService: MessageService,
    private fb: FormBuilder
  ) {
    this.costCenterForm = this.fb.group({
      parentCostCenterId: [null],
      nameAR: ['', [Validators.required]],
      nameEN: ['', [Validators.required]],
      costLevel: [0, [Validators.required]],
      isActive: [true, [Validators.required]],
      isParent: [true, Validators.required],
      allowPosting: true,
      isExpenses: true,
      displayOrder: 0,
    });
  }

  ngOnInit(): void {
    this.loadCostCenters();
    this.userRole = sessionStorage.getItem('role');
  }

  loadCostCenters() {
    this.financeService
      .GetCostCenterTreeHierarchicalData(this.searchText)
      .subscribe((res: any) => {
        const mapCostCenters = (list: any[]): any[] =>
          list.map((costCenter) => ({
            ...costCenter,
            expanded: false,
            children: costCenter.children
              ? mapCostCenters(costCenter.children)
              : [],
          }));

        this.hierarchicalCostCenters = mapCostCenters(res.result);
        console.log('CostCenters tree:', this.hierarchicalCostCenters);
      });
  }

  search() {
    let found = false;

    const searchLower = this.searchText?.toLowerCase() || '';

    const traverse = (costCenter: any) => {
      costCenter.highlight = false;
      if (costCenter.nameAR.toLowerCase().includes(searchLower)) {
        costCenter.highlight = true;
        found = true;
      }
      if (costCenter.children?.length) {
        costCenter.expanded = true;
        costCenter.children.forEach((child: any) => traverse(child));
      }
    };

    this.hierarchicalCostCenters.forEach((costCenter: any) =>
      traverse(costCenter)
    );

    if (!found) {
      this.messageService.add({
        severity: 'error',
        summary: 'حدث خطأ',
        detail: 'لا يوجد مركز تكلفة بهذا الإسم',
      });
    }
    if (searchLower === '') {
      this.loadCostCenters();
    }
  }

  toggle(costCenter: any) {
    costCenter.expanded = !costCenter.expanded;
  }

  createCostCenter(parent: any) {
    this.isEditMode = false;

    const newLevel = parent ? (parent.costLevel || 0) + 1 : 1;

    this.costCenterForm.reset({
      nameAR: '',
      nameEN: '',
      costCenterNumber: '',
      isParent: false,
      isActive: true,
      parentCostCenterId: parent?.id || null,
      costLevel: newLevel,
      allowPosting: true,
      isExpenses: true,
      displayOrder: 0,
    });

    this.selectedParent = parent;

    const modalElement = document.getElementById('addCostCenterModal');
    if (modalElement) {
      const modal = new bootstrap.Modal(modalElement);
      modal.show();
    }
  }

  addCostCenter() {
    if (this.costCenterForm.invalid) {
      this.costCenterForm.markAllAsTouched();
      return;
    }
    const formData = { ...this.costCenterForm.getRawValue() };
    console.log(formData);

    if (this.isEditMode && this.currentCostCenterId) {
      this.financeService
        .updateCostCenter(this.currentCostCenterId, formData)
        .subscribe({
          next: (res: any) => {
            if (res.isSuccess === true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              this.loadCostCenters();
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل التعديل',
                detail: `${res.message}`,
              });
            }
          },
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.financeService.addCostCenter(formData).subscribe({
        next: (res: any) => {
          this.costCenterData = res.result;
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            this.costCenterForm.reset();
            this.loadCostCenters();
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
            console.log(res);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          console.log(formData);
        },
      });
    }
  }
  editCostCenter(id: number) {
    this.isEditMode = true;
    this.currentCostCenterId = id;

    this.financeService.getCostCenterById(id).subscribe({
      next: (res: any) => {
        this.costCenterData = res.result;
        console.log(this.costCenterData);
        this.costCenterForm.patchValue({
          nameAR: this.costCenterData.nameAR,
          nameEN: this.costCenterData.nameEN,
          costCenterNumber: this.costCenterData.costCenterNumber,
          isParent: this.costCenterData.isParent,
          parentAccountId: this.costCenterData.parentAccountId,
          isActive: this.costCenterData.isActive,
          allowPosting: this.costCenterData.allowPosting,
          isExpenses: this.costCenterData.isExpenses,
          displayOrder: this.costCenterData.displayOrder,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addCostCenterModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات مركز التكلفة:', err);
      },
    });
  }
  deleteCostCenter(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف هذا مركز التكلفة',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financeService.deleteCostCenter(id).subscribe({
          next: () => {
            this.loadCostCenters();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: 'تم حذف مركز التكلفة بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل حذف مركز التكلفة:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: 'فشل حذف مركز التكلفة',
            });
          },
        });
      }
    });
  }

  toggleAll() {
    this.allExpanded = !this.allExpanded;
    this.hierarchicalCostCenters.forEach((costCenter) =>
      this.setExpandRecursive(costCenter, this.allExpanded)
    );
  }
  setExpandRecursive(costCenter: any, expand: boolean) {
    costCenter.expanded = expand;
    if (costCenter.children && costCenter.children.length > 0) {
      costCenter.children.forEach((child: any) =>
        this.setExpandRecursive(child, expand)
      );
    }
  }
  resetForm() { }
}
