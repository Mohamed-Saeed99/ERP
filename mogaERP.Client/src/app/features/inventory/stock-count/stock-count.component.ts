import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators, FormArray } from '@angular/forms';
import html2pdf from 'html2pdf.js';
import { MessageService } from 'primeng/api';
import { FinanceService } from '../../../core/services/finance.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
declare var bootstrap: any;
@Component({
  selector: 'app-stock-count',
  templateUrl: './stock-count.component.html',
  styleUrl: './stock-count.component.css',
  providers: [MessageService],
})
export class StockCountComponent {
  stockCounts!: any;
  selectedStockCount!: any;
  stores!: any;
  total = 0;
  searchTerm: string = '';
  isFilterOpen: boolean = false;
  filtersConfig: any[] = [];
  filterStockCounts: any[] = [];
  pagingFilterModel: any = {
    searchText: '',
    currentPage: 1,
    pageSize: 16,
    filterList: [],
  };
  pagingFilterModelSelect: any = {
    searchText: '',
    currentPage: 1,
    pageSize: 100,
    filterList: [],
  };
  selectedStoreId: number | null = null;
  selectedStoreName = '';
  stockSheet: any[] = [];
  today = new Date();
  //
  stockCountForm!: FormGroup;
  constructor(
    private inventoryService: FinanceService,
    private sysSettingsService: SysSettingsService,
    private fb: FormBuilder,
    private toastrService: MessageService,
  ) {
    this.stockCountForm = this.fb.group({
      storeId: [null, Validators.required],
      notes: [''],
      items: this.fb.array([]),
    });
  }
  get itemsFormArray(): FormArray {
    return this.stockCountForm.get('items') as FormArray;
  }
  ngOnInit() {
    this.getStockCounts();
    this.getStores();
  }
  getStockCounts() {
    this.inventoryService.getStockCounts(this.pagingFilterModel).subscribe({
      next: (res: any) => {
        this.stockCounts = res.result;
        this.total = res.totalRecords;
      },
    });
  }
  getStores() {
    this.sysSettingsService.getAllStores('').subscribe({
      next: (res: any) => {
        this.stores = res.result;
      },
    });
  }
  onPageChange(event: any) {
    this.pagingFilterModel.currentPage = event;
  }
  openDetailsModal(count: any) {
    this.inventoryService.getStockCountById(count.id).subscribe({
      next: (res: any) => {
        this.selectedStockCount = res.result;

        const modal = new bootstrap.Modal(
          document.getElementById('inventoryCountDetailsModal') as HTMLElement,
        );
        modal.show();
      },
    });
  }
  //

  loadStockSheet() {
    const storeId = this.stockCountForm.value.storeId;

    this.inventoryService.getStockSheet(storeId).subscribe((res) => {
      this.itemsFormArray.clear();

      res.result.forEach((item: any) => {
        this.itemsFormArray.push(
          this.fb.group({
            itemId: [item.itemId],
            itemName: [item.itemName],
            systemQuantity: [item.systemQuantity],
            actualQuantity: [item.systemQuantity, Validators.required],
            difference: [0],
          }),
        );
      });
    });
  }

  calculateDifference(index: number) {
    const row = this.itemsFormArray.at(index);
    const systemQty = row.value.systemQuantity;
    const actualQty = row.value.actualQuantity;

    row.patchValue({
      difference: actualQty - systemQty,
    });
  }

  getStatusDotClass(count: any): string {
    if (count.statusLabel === 'سليم') {
      return 'bg-success';
    } else if (count.statusLabel === 'غير سليم') {
      return 'bg-danger';
    }

    return 'bg-danger';
  }

  addStockCount() {
    this.inventoryService
      .addCountingStock(this.stockCountForm.value)
      .subscribe({
        next: (res: any) => {
          this.getStockCounts();
          this.stockCountForm.reset();
          this.itemsFormArray.clear();
          if (res.isSuccess === true) {
            this.toastrService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
          } else {
            this.toastrService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: `${res.message}`,
            });
          }
        },
      });
  }

  search() {
    this.pagingFilterModel.currentPage = 1;
    this.getStockCounts();
  }
  resetSearch() {
    this.searchTerm = '';
    this.getStockCounts();
  }

  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterStockCounts = this.stockCounts.filter(
      (reciptPermission: any) => {
        let matches = true;

        if (filters['documentNumber']) {
          matches =
            matches &&
            reciptPermission.documentNumber === filters['documentNumber'];
        }
        if (filters['isPaid'] !== undefined && filters['isPaid'] !== '') {
          matches = matches && reciptPermission.isPaid === filters['isPaid'];
        }

        return matches;
      },
    );
  }
  generateStockSheetPdf() {
    // if (!this.selectedStoreId) return;
    // const store = this.stores.find((s: any) => s.id === this.selectedStoreId);
    // this.selectedStoreName = store?.name ?? '';
    // this.inventoryService
    //   .getStockSheet(this.selectedStoreId)
    //   .subscribe((res) => {
    //     this.stockSheet = res.result;
    //     setTimeout(() => {
    //       const element = document.getElementById('stock-sheet-pdf');
    //       const options = {
    //         margin: 10,
    //         filename: `كشف-جرد-${this.selectedStoreName}.pdf`,
    //         image: { type: 'jpeg', quality: 0.98 },
    //         html2canvas: { scale: 2 },
    //         jsPDF: {
    //           unit: 'mm',
    //           format: 'a4',
    //           orientation: 'portrait',
    //         },
    //       };
    //       html2pdf().from(element).set(options).save();
    //     }, 300);
    //   });
  }
}
