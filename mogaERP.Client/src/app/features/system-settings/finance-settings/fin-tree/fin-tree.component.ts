import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FinanceService } from '../../../../core/services/finance.service';
import {
  trigger,
  state,
  style,
  transition,
  animate,
} from '@angular/animations';
import { MessageService } from 'primeng/api';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AccountTree } from '../../../../core/models/fin-tree/fin-tree-container/accountTree';
import { AccountType } from '../../../../core/models/fin-tree/fin-tree-container/accountType';
import { CostCenters } from '../../../../core/models/fin-tree/cost-center/costCenter';
import { forkJoin } from 'rxjs';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
declare var bootstrap: any;
import * as XLSX from 'xlsx-js-style';

@Component({
  selector: 'app-fin-tree',
  templateUrl: './fin-tree.component.html',
  styleUrls: ['./fin-tree.component.css'],
  providers: [MessageService],
  animations: [
    trigger('slideToggle', [
      state('collapsed', style({ height: '0px', opacity: 0, padding: '0px' })),
      state('expanded', style({ height: '*', opacity: 1, padding: '*' })),
      transition('collapsed <=> expanded', animate('300ms ease')),
    ]),
    trigger('fadeInOut', [
      transition(':enter', [
        style({ opacity: 0, transform: 'scale(0.8)' }),
        animate('200ms ease-out', style({ opacity: 1, transform: 'scale(1)' })),
      ]),
      transition(':leave', [
        animate(
          '200ms ease-in',
          style({ opacity: 0, transform: 'scale(0.8)' })
        ),
      ]),
    ]),
  ],
})
export class FinTreeComponent implements OnInit {
  @ViewChild('fileInput') fileInput!: ElementRef<HTMLInputElement>;
  //
  allExpanded: boolean = false;
  //
  hierarchicalAccounts: AccountTree[] = [];
  accounts: AccountTree[] = [];
  accountTypes: AccountType[] = [];
  costCenters: CostCenters[] = [];
  searchText: string = '';
  showClearButton: boolean = false;
  isEditMode: boolean = false;
  accountForm!: FormGroup;
  //
  currentAccountId: number | null = null;
  accountData: any;
  selectedParent: any;
  //
  userRole: string | null = null;
  constructor(
    private financeService: FinanceService,
    private messageService: MessageService,
    private fb: FormBuilder
  ) {
    this.accountForm = this.fb.group({
      parentAccountId: [null],
      nameAR: ['', [Validators.required]],
      nameEN: ['', [Validators.required]],
      accountLevel: [0, [Validators.required]],
      AccountType: [null, [Validators.required]],
      isParent: [true, [Validators.required]],
      isActive: [true, [Validators.required]],
      costCenterId: [null],
      accountNature: [1, [Validators.required]],
    });
  }

  ngOnInit(): void {
    this.loadAccounts();
    this.loadFormData();
    this.userRole = sessionStorage.getItem('role');
  }

  loadAccounts() {
    this.financeService
      .GetAccountTreeHierarchicalData(this.searchText)
      .subscribe((res: any) => {
        const mapAccounts = (list: any[]): any[] =>
          list.map((acc) => ({
            ...acc,
            expanded: false,
            children: acc.children ? mapAccounts(acc.children) : [],
          }));

        this.hierarchicalAccounts = mapAccounts(res.result);
        console.log('Accounts tree:', this.hierarchicalAccounts);
      });
  }

  loadFormData() {
    forkJoin({
      accounts: this.financeService.getAllAccounts(),
      // accountTypes: this.financeService.getAllAccountTypes(1, 100, '', true),
      costCenters: this.financeService.getAllCostCenters(),
    }).subscribe((res: any) => {
      this.accounts = res.accounts.result;
      // this.accountTypes = res.accountTypes.result.data;
      this.costCenters = this.extractLeafCostCenter(res.costCenters.result);
      console.log('accounts', this.accounts);
      console.log('accountTypes', this.accountTypes);
      console.log('costCenters', this.costCenters);
    });
  }

  search() {
    let found = false;

    const searchLower = this.searchText?.toLowerCase() || '';

    const traverse = (account: any) => {
      account.highlight = false;
      if (account.nameAR.toLowerCase().includes(searchLower)) {
        account.highlight = true;
        found = true;
      }
      if (account.children?.length) {
        account.expanded = true;
        account.children.forEach((child: any) => traverse(child));
      }
    };

    this.hierarchicalAccounts.forEach((acc: any) => traverse(acc));

    if (!found) {
      this.messageService.add({
        severity: 'error',
        summary: 'حدث ',
        detail: 'لا يوجد حساب بهذا الإسم',
      });
    }
    if (searchLower === '') {
      this.loadAccounts();
    }
  }

  toggle(account: any) {
    account.expanded = !account.expanded;
  }

  createAccount(parent: any) {
    this.isEditMode = false;

    const newLevel = parent ? (parent.accountLevel || 0) + 1 : 1;

    this.accountForm.reset({
      parentAccountId: parent?.id || null,
      nameAR: '',
      nameEN: '',
      accountLevel: newLevel,
      accountTypeId: '',
      isParent: true,
      isActive: true,
      costCenterId: null,
      accountNature: 1,
    });

    this.selectedParent = parent;

    const modalElement = document.getElementById('addAccountModal');
    if (modalElement) {
      const modal = new bootstrap.Modal(modalElement);
      modal.show();
    }
  }

  addAccount() {
    if (this.accountForm.invalid) {
      this.accountForm.markAllAsTouched();
      return;
    }
    const formData = { ...this.accountForm.getRawValue() };
    console.log(formData);

    if (this.isEditMode && this.currentAccountId) {
      this.financeService
        .updateAccount(this.currentAccountId, formData)
        .subscribe({
          next: (res: any) => {
            if (res.isSuccess === true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم التعديل',
                detail: `${res.message}`,
              });
              this.loadAccounts();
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
      this.financeService.addAccount(formData).subscribe({
        next: (res: any) => {
          this.accountData = res.result;
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة',
              detail: `${res.message}`,
            });
            this.accountForm.reset();
            this.loadAccounts();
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
  editAccount(id: number) {
    this.isEditMode = true;
    this.currentAccountId = id;

    this.financeService.getAccountById(id).subscribe({
      next: (res: any) => {
        this.accountData = res.result;
        console.log(this.accountData);
        const accountNatureValue =
          this.accountData.accountNature === 'Debit'
            ? 1
            : this.accountData.accountNature === 'Credit'
              ? 2
              : null;
        this.accountForm.patchValue({
          nameAR: this.accountData.nameAR,
          nameEN: this.accountData.nameEN,
          accountLevel: this.accountData.accountLevel,
          accountTypeId: this.accountData.accountTypeId,
          isParent: this.accountData.isParent,
          parentAccountId: this.accountData.parentAccountId,
          isActive: this.accountData.isActive,
          costCenterId: this.accountData.costCenterId,
          accountNature: accountNatureValue,
        });

        const modal = new bootstrap.Modal(
          document.getElementById('addAccountModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات الحساب:', err);
      },
    });
  }
  deleteAccount(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل أنت متأكد من حذف هذا الحساب',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.financeService.deleteAccount(id).subscribe({
          next: () => {
            this.loadAccounts();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: 'تم حذف الحساب بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل حذف الحساب:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الحذف',
              detail: 'فشل حذف الحساب',
            });
          },
        });
      }
    });
  }
  //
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
  toggleAll() {
    this.allExpanded = !this.allExpanded;
    this.hierarchicalAccounts.forEach((acc) =>
      this.setExpandRecursive(acc, this.allExpanded)
    );
  }
  setExpandRecursive(account: any, expand: boolean) {
    account.expanded = expand;
    if (account.children && account.children.length > 0) {
      account.children.forEach((child: any) =>
        this.setExpandRecursive(child, expand)
      );
    }
  }
  resetForm() { }
  //
  getAccountColor(level: number, highlight: boolean = false): string {
    if (highlight) return 'var(--second-color)';

    const baseColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--text-color-2')
      .trim();

    const lighten = Math.min(level * 12, 60);
    return this.lightenColor(baseColor, lighten);
  }

  lightenColor(color: string, percent: number): string {
    const ctx = document.createElement('canvas').getContext('2d');
    if (!ctx) return color;
    ctx.fillStyle = color;
    const computed = ctx.fillStyle;
    const rgb = computed.match(/\d+/g);
    if (!rgb) return color;
    const [r, g, b] = rgb.map(Number);
    const newR = Math.min(255, r + (255 - r) * (percent / 100));
    const newG = Math.min(255, g + (255 - g) * (percent / 100));
    const newB = Math.min(255, b + (255 - b) * (percent / 100));
    return `rgb(${newR}, ${newG}, ${newB})`;
  }

  exportTreeToCSV() {
    const rows: any[] = [];

    const traverse = (accounts: any[]) => {
      for (const acc of accounts) {
        rows.push({
          Id: acc.id,
          AccountNumber: acc.accountNumber,
          ParentAccountId: acc.parentAccountId || '',
          AccountLevel: acc.accountLevel,
          AccountType: acc.accountType,
          NameAR: acc.nameAR,
          NameEN: acc.nameEN || '',
          IsParent: acc.isParent ? 'TRUE' : 'FALSE',
          AllowPosting: acc.allowPosting ? 'TRUE' : 'FALSE',
          AccountNature: acc.accountNature,
          IsActive: acc.isActive ? 'TRUE' : 'FALSE',
          IsDeleted: acc.isDeleted ? 'TRUE' : 'FALSE',
          CostCenterId: acc.costCenterId || '',
          PreDebit: acc.preDebit || 0,
          PreCredit: acc.preCredit || 0,
        });

        if (acc.children && acc.children.length) {
          traverse(acc.children);
        }
      }
    };

    traverse(this.hierarchicalAccounts);

    const csvHeader = [
      'Id',
      'AccountNumber',
      'ParentAccountId',
      'AccountLevel',
      'AccountType',
      'NameAR',
      'NameEN',
      'IsParent',
      'AllowPosting',
      'AccountNature',
      'IsActive',
      'IsDeleted',
      'CostCenterId',
      'PreDebit',
      'PreCredit',
    ].join(',');

    const csvContent =
      csvHeader +
      '\n' +
      rows
        .map((r) =>
          [
            r.Id,
            r.AccountNumber,
            r.ParentAccountId,
            r.AccountLevel,
            r.AccountType,
            r.NameAR,
            r.NameEN,
            r.IsParent,
            r.AllowPosting,
            r.AccountNature,
            r.IsActive,
            r.IsDeleted,
            r.CostCenterId,
            r.PreDebit,
            r.PreCredit,
          ].join(',')
        )
        .join('\n');

    const blob = new Blob(['\uFEFF' + csvContent], {
      type: 'text/csv;charset=utf-8;',
    });
    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = 'شجرة_الحسابات.csv';
    link.click();
  }

  exportTreeToPDF() {
    const element = document.getElementById('treeToPDFHidden');
    if (!element) return;

    const opt = {
      margin: 0.5,
      filename: 'شجرة_الحسابات.pdf',
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2, useCORS: true },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' as const },
      pagebreak: { mode: ['avoid-all', 'css', 'legacy'] },
    };

    html2pdf().from(element).set(opt).save();
  }
  getAccountBackground(level: number): string {
    const base = 250 - level * 10;
    return `rgb(${base}, ${base}, ${base})`;
  }
  onFileSelected(event: any) {
    const file: File = event.target.files[0];
    if (file) {
      this.financeService.importAccounts(file).subscribe({
        next: (res) => console.log('تم الاستيراد بنجاح', res),
        error: (err) => console.error('حصل خطأ', err),
      });
    }
  }

  //
  private flattenTree(accounts: any[], level = 0): any[] {
    let flat: any[] = [];

    for (const acc of accounts) {
      flat.push({
        Id: acc.id,
        AccountNumber: acc.accountNumber,
        ParentAccountId: acc.parentAccountId ?? '',
        AccountLevel: acc.accountLevel ?? level,
        AccountType: acc.accountType ?? '',
        NameAR: acc.nameAR,
        NameEN: acc.nameEN,
        IsParent: acc.isParent,
        AllowPosting: acc.allowPosting,
        AccountNature: acc.accountNature ?? '',
        IsActive: acc.isActive,
        IsDeleted: acc.isDeleted,
        CostCenterId: acc.costCenterId ?? '',
        PreDebit: acc.preDebit ?? 0,
        PreCredit: acc.preCredit ?? 0,
        Level: level,
      });

      if (acc.children?.length) {
        flat = flat.concat(this.flattenTree(acc.children, level + 1));
      }
    }

    return flat;
  }

  exportToExcel() {
    // 1) Flatten the tree
    const flatData = this.flattenTree(this.hierarchicalAccounts);

    // 2) Column order to match your CSV header
    const headers = [
      'Id',
      'AccountNumber',
      'ParentAccountId',
      'AccountLevel',
      'AccountType',
      'NameAR',
      'NameEN',
      'IsParent',
      'AllowPosting',
      'AccountNature',
      'IsActive',
      'IsDeleted',
      'CostCenterId',
      'PreDebit',
      'PreCredit',
      'Level',
    ];

    // 3) بناء صف الهيدر
    const worksheetData = [
      headers, // header row
      ...flatData.map((row) => headers.map((h) => row[h])),
    ];

    // 4) تحويله لشيت مع ستايلات
    const worksheet = XLSX.utils.aoa_to_sheet(worksheetData);

    // 5) ستايل الهيدر
    headers.forEach((h, index) => {
      const cell = worksheet[XLSX.utils.encode_cell({ r: 0, c: index })];
      cell.s = {
        font: { bold: true, sz: 12, color: { rgb: 'FFFFFF' } },
        fill: { fgColor: { rgb: '4472C4' } },
        alignment: { horizontal: 'center', vertical: 'center' },
      };
    });

    // 6) تنسيق الصفوف حسب Level (indent)
    flatData.forEach((row, i) => {
      const excelRowIndex = i + 1;

      const indent = row.Level * 2;

      headers.forEach((h, colIndex) => {
        const cell =
          worksheet[XLSX.utils.encode_cell({ r: excelRowIndex, c: colIndex })];

        if (!cell) return;

        cell.s = {
          alignment: {
            horizontal: colIndex === 1 || colIndex === 5 ? 'right' : 'center',
            indent: indent,
          },
        };
      });
    });

    // 7) Workbook
    const workbook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(workbook, worksheet, 'AccountsTree');

    // 8) Download
    XLSX.writeFile(workbook, 'AccountsTree.xlsx');
  }
}
