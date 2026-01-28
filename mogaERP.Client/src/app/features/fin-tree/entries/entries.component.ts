import {
  Component,
  ViewChild,
  ElementRef,
  EventEmitter,
  Output,
} from '@angular/core';
import { DailyEntry } from '../../../core/models/fin-tree/entries';
import {
  FormGroup,
  FormBuilder,
  Validators,
  FormArray,
  AbstractControl,
} from '@angular/forms';
import { MessageService } from 'primeng/api';
import { FinanceService } from '../../../core/services/finance.service';
import { forkJoin } from 'rxjs';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
declare var bootstrap: any;

@Component({
  selector: 'app-entries',
  templateUrl: './entries.component.html',
  styleUrl: './entries.component.css',
  providers: [MessageService],
})
export class EntriesComponent {
  @ViewChild('entryDetailsPDF', { static: false }) entryDetailsPDF!: ElementRef;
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
  currentEntryId: number | null = null;
  isFilter: boolean = false;
  //
  entries!: DailyEntry[];
  selectedRestriction!: any;
  restrictionTypes!: any;
  accountingGuidance!: any;
  accounts!: any;
  costCenters!: any;

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  addEntryForm!: FormGroup;
  // Handlers
  totalDebit: number = 0;
  totalCredit: number = 0;
  isBalanced: boolean = false;
  //filter
  filterentries: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;

  constructor(
    private fb: FormBuilder,
    private finTreeService: FinanceService,
    private messageService: MessageService
  ) {
    this.addEntryForm = this.fb.group({
      restrictionDate: [this.formatDateTimeLocal(new Date()), Validators.required],
      restrictionType: ['', Validators.required],
      accountingGuidance: ['', Validators.required],
      description: ['', Validators.required],
      details: this.fb.array([this.createdetilsGroup()]),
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
  createdetilsGroup(): FormGroup {
    const group = this.fb.group({
      accountId: [null, Validators.required],
      debit: [0, [Validators.required, Validators.min(1)]],
      credit: [0, [Validators.required, Validators.min(1)]],
      costCenterId: [null, Validators.required],
      note: [''],
    });

    group.get('debit')?.valueChanges.subscribe((value) => {
      if (value && value > 0) {
        group.get('credit')?.setValue(0);
        group.get('credit')?.disable({ emitEvent: false });
      } else {
        group.get('credit')?.enable({ emitEvent: false });
      }
      this.calculateTotals();
    });

    group.get('credit')?.valueChanges.subscribe((value) => {
      if (value && value > 0) {
        group.get('debit')?.setValue(0);
        group.get('debit')?.disable({ emitEvent: false });
      } else {
        group.get('debit')?.enable({ emitEvent: false });
      }
      this.calculateTotals();
    });

    return group;
  }

  get details(): FormArray {
    return this.addEntryForm.get('details') as FormArray;
  }

  addItemRow() {
    this.details.push(this.createdetilsGroup());
    this.calculateTotals();
  }

  removeItemRow(index: number) {
    if (this.details.length > 1) {
      this.details.removeAt(index);
      this.calculateTotals();
    }
  }
  calculateTotals() {
    this.totalDebit = 0;
    this.totalCredit = 0;

    this.details.controls.forEach((group: AbstractControl) => {
      const debit = +group.get('debit')?.value || 0;
      const credit = +group.get('credit')?.value || 0;
      this.totalDebit += debit;
      this.totalCredit += credit;
    });
    this.isBalanced = this.totalDebit === this.totalCredit;
  }

  ngOnInit() {
    this.loadEntries();
    this.getAccounts();
    this.getCostCenters();
    this.userRole = sessionStorage.getItem('role');
    // this.getEntryTypes();
    // this.getAccountingGuidance();
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }
  // CRUD
  loadEntries() {
    this.finTreeService
      .getDailyEntries(
        this.currentPage,
        this.pageSize,
        this.searchTerm,
        'Id',
        true
      )
      .subscribe({
        next: (res: any) => {
          this.entries = res.result.data;
          this.totalCount = res.result.totalCount;
          console.log('entries', this.entries);
          if (!this.filtersInitialized) {
            const restrictionTypeNames = Array.from(
              new Set(
                this.entries
                  .map(
                    (t: { restrictionTypeName: any }) => t?.restrictionTypeName
                  )
                  .filter(Boolean)
              )
            );
            const accountingGuidanceNames = Array.from(
              new Set(
                this.entries
                  .map(
                    (t: { accountingGuidanceName: any }) =>
                      t?.accountingGuidanceName
                  )
                  .filter(Boolean)
              )
            );

            this.filtersConfig = [
              {
                key: 'restrictionTypeName',
                type: 'select',
                label: 'النوع',
                options: restrictionTypeNames.map((s) => ({
                  name: s,
                  value: s,
                })),
              },
              {
                key: 'accountingGuidanceName',
                type: 'select',
                label: 'التوجيه المحاسبي',
                options: accountingGuidanceNames.map((p) => ({
                  name: p,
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
        error: (err) => {
          console.error('Error fetching entries', err);
        },
      });
  }
  openEntryDetails(id: number) {
    this.getEntryById(id);

    const modalElement = document.getElementById('entryDetailsModal');
    if (modalElement) {
      let modal = bootstrap.Modal.getInstance(modalElement);
      if (!modal) {
        modal = new bootstrap.Modal(modalElement);
      }
      modal.show();
    }
  }
  getEntryById(id: number) {
    this.finTreeService.getDailyEntryById(id).subscribe({
      next: (res: any) => {
        this.selectedRestriction = res.result;
        console.log('selectedRestriction', this.selectedRestriction);
      },
      error: (err) => {
        console.error('Error fetching entry', err);
      },
    });
  }
  trackByEntry(index: number, item: DailyEntry) {
    return item.id;
  }
  getAccounts() {
    this.finTreeService.GetAccountTreeHierarchicalData('').subscribe({
      next: (res: any) => {
        this.accounts = this.extractLeafAccounts(res.result);
        console.log('Filterated Accounts:', this.accounts);
      },
      error: (err: any) => {
        console.log(err);
      },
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

  getCostCenters() {
    this.finTreeService.GetCostCenterTreeHierarchicalData('').subscribe({
      next: (res: any) => {
        this.costCenters = this.extractLeafCostCenter(res.result);
        console.log('Filterated Cost Centers:', this.costCenters);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
  }
  extractLeafCostCenter(nodes: any[]): any[] {
    let result: any[] = [];

    for (const node of nodes) {
      if (node.isParent === false) {
        result.push(node);
      }
      if (node.children && node.children.length > 0) {
        result = result.concat(this.extractLeafCostCenter(node.children));
      }
    }
    return result;
  }
  getEntryTypes() {
    this.finTreeService.getEntryTypes().subscribe({
      next: (res: any) => {
        this.restrictionTypes = res.result;
        console.log('Filterated Entry Types:', this.restrictionTypes);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
  }
  getAccountingGuidance() {
    this.finTreeService
      .getAccountingGuidance(1, 100, '', 'Id', true)
      .subscribe({
        next: (res: any) => {
          this.accountingGuidance = res.result;
          console.log(
            'Filterated Accounting Guidances:',
            this.accountingGuidance
          );
        },
        error: (err: any) => {
          console.log(err);
        },
      });
  }
  addEntry() {
    if (this.addEntryForm.invalid) {
      this.addEntryForm.markAllAsTouched();
      this.checkFormErrors(this.addEntryForm);
      return;
    }

    const formData = this.addEntryForm.getRawValue();
    formData.restrictionNumber = String(formData.restrictionNumber);
    formData.ledgerNumber = String(formData.ledgerNumber);
    formData.restrictionTypeId = Number(formData.restrictionTypeId);
    formData.details = formData.details.map((item: any) => ({
      accountId: Number(item.accountId),
      debit: Number(item.debit),
      credit: Number(item.credit),
      costCenterId: Number(item.costCenterId),
      note: item.note,
    }));
    if (this.isEditMode && this.currentEntryId !== null) {
      this.finTreeService
        .updateDailyEntry(this.currentEntryId, formData)
        .subscribe({
          next: () => {
            this.loadEntries();
            this.messageService.add({
              severity: 'success',
              summary: 'نجاح',
              detail: 'تم التعديل بنجاح',
            });
            this.addEntryForm.reset();
            this.isEditMode = false;
            this.currentEntryId = null;
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
          },
        });
    } else {
      this.finTreeService.addDailyEntry(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          console.log(formData);
          this.loadEntries();
          this.messageService.add({
            severity: 'success',
            summary: 'نجاح',
            detail: 'تم الإضافة بنجاح',
          });
          // this.closeModal();
          this.addEntryForm.reset();
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل',
            detail: 'فشل الإضافة',
          });
        },
      });
    }
  }
  restriction!: any;
  editEntry(id: number) {
    this.isEditMode = true;
    this.currentEntryId = id;

    this.finTreeService.getDailyEntryById(id).subscribe({
      next: (data: any) => {
        this.restriction = data.result;
        console.log(this.restriction);
        this.addEntryForm.patchValue({
          restrictionNumber: this.restriction.restrictionNumber,
          restrictionDate: this.restriction.restrictionDate,
          restrictionTypeId: this.restriction.restrictionTypeId,
          ledgerNumber: this.restriction.ledgerNumber,
          details: this.restriction.details,
        });
        this.restriction.details.forEach((item: any) => {
          this.details.push(
            this.fb.group({
              accountId: [item.accountId, Validators.required],
              debit: [item.debit, Validators.required],
              credit: [item.credit, Validators.required],
              costCenterId: [item.costCenterId, Validators.required],
              note: [item.note || ''],
            })
          );
        });

        const modal = new bootstrap.Modal(
          document.getElementById('entriesModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الخزنة:', err);
      },
    });
  }
  deleteEntry(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا القيد؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.finTreeService.deleteDailyEntry(id).subscribe({
          next: () => {
            this.loadEntries();
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
          },
        });
      }
    });
  }

  postDailyEntry(id: number | undefined) {
    if (!id) return;

    this.finTreeService.postDailyEntry(id).subscribe(result => {
      if (result.isSuccess) {
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم ترحيل القيد بنجاح',
        });
        this.loadEntries();
      } else {
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: result.message || 'حدث خطأ أثناء الترحيل',
        });
      }
    });
  }


  //
  generateEntryPDFById(id: number) { }
  get math() {
    return Math;
  }
  // pagination handlers
  search() {
    this.currentPage = 1;
    this.loadEntries();
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadEntries();
  }
  //
  checkFormErrors(formGroup: FormGroup | FormArray, path: string = '') {
    Object.keys(formGroup.controls).forEach((key) => {
      const control = formGroup.get(key);
      const controlPath = path ? `${path}.${key}` : key;

      if (control instanceof FormGroup || control instanceof FormArray) {
        this.checkFormErrors(control, controlPath);
      } else if (control && control.invalid) {
        console.warn(`Invalid field: ${controlPath}`, control.errors);
      }
    });
  }
  // exportToPDF() {
  //   const element = document.getElementById('printableEntryDetails');
  //   if (!element) {
  //     console.error('PDF element not found');
  //     return;
  //   }
  //   document.body.classList.add('print-mode');

  //   // const options: any = {
  //   //   margin: 0.5,
  //   //   filename: 'تفاصيل قيد رقم ' + this.selectedRestriction?.restrictionNumber,
  //   //   image: { type: 'jpeg' as 'jpeg', quality: 0.98 },
  //   //   html2canvas: { scale: 2 },
  //   //   jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' },
  //   // };

  //   if (element) {
  //     const opt = {
  //       margin: 0,
  //       filename:
  //         'تفاصيل_قيد_رقم_ ' +
  //         this.selectedRestriction?.restrictionNumber +
  //         '.pdf',
  //       image: { type: 'jpeg' as const, quality: 0.98 },
  //       html2canvas: { scale: 2 },
  //       jsPDF: {
  //         unit: 'in',
  //         format: 'a4',
  //         orientation: 'portrait' as const,
  //       },
  //     };
  //     html2pdf()
  //       .set(opt)
  //       .from(element)
  //       .save()
  //       .then(() => {
  //         document.body.classList.remove('print-mode');
  //         element.classList.add('d-none');
  //       })
  //       .catch(() => {
  //         document.body.classList.remove('print-mode');
  //         element.classList.add('d-none');
  //       });
  //   }
  // }
  exportToPDF(id: number) {
    this.finTreeService.getDailyEntryById(id).subscribe({
      next: (res: any) => {
        this.selectedRestriction = res.result;
        console.log(this.selectedRestriction);
        setTimeout(() => {
          const element = document.getElementById('printableEntryDetails');
          if (!element) return;
          document.body.classList.add('print-mode');
          if (element) {
            const opt = {
              margin: 0,
              filename:
                'قيد_رقم_ ' +
                this.selectedRestriction?.restrictionNumber +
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
              })
              .catch(() => {
                document.body.classList.remove('print-mode');
              });
          }
        }, 500);
      },
      error: (err) => {
        console.error('فشل تحميل بيانات القيد:', err);
      },
    });
  }
  getTotalDebit(): number {
    return (
      this.selectedRestriction?.details?.reduce(
        (acc: number, x: any) => acc + x.debit,
        0
      ) || 0
    );
  }

  getTotalCredit(): number {
    return (
      this.selectedRestriction?.details?.reduce(
        (acc: number, x: any) => acc + x.credit,
        0
      ) || 0
    );
  }

  getCostCenterName(id: number): string {
    const costCenter = this.costCenters.find((cc: any) => cc.id === id);
    return costCenter ? costCenter.nameAR : '---';
  }

  getArabicName(name: string): string {
    switch (name) {
      case 'Treasury':
        return 'الخزينة';
      case 'Manufacturing':
        return 'التصنيع';
      case 'Banks':
        return 'البنوك';
      case 'Stores':
        return 'المخازن';
      case 'Revenues':
        return 'الإيرادات';
      case 'Accrual':
        return 'الاستحقاق';
      case 'OpeningEntry':
        return 'قيد افتتاحي';
      case 'ClosingEntry':
        return 'قيد اقفال';
      case 'CompoundEntry':
        return 'قيد مركب';
      case 'DoubleEntry':
        return 'قيد مزدوج';
      default:
        return name;
    }
  }

  resetForm() {
    this.addEntryForm.reset();
    this.isEditMode = false;
    this.currentEntryId = null;
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterentries = this.entries.filter((entry: any) => {
      let matches = true;

      if (filters['restrictionTypeName']) {
        matches =
          matches &&
          entry.restrictionTypeName === filters['restrictionTypeName'];
      }
      if (filters['accountingGuidanceName']) {
        matches =
          matches &&
          entry.accountingGuidanceName === filters['accountingGuidanceName'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
  getTotalDebitForShow(entry: any): number {
    return entry.details.reduce(
      (total: number, d: any) => total + (d.debit || 0),
      0
    );
  }

  getTotalCreditForShow(entry: any): number {
    return entry.details.reduce(
      (total: number, d: any) => total + (d.credit || 0),
      0
    );
  }
}
