import { Component } from '@angular/core';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
import { HrService } from '../../../core/services/hr.service';

@Component({
  selector: 'app-permissions',
  templateUrl: './permissions.component.html',
  styleUrl: './permissions.component.css',
  providers: [MessageService],
})
export class PermissionsComponent {
  users: any = [];
  selectedUserId: any = '';
  permissionTree = [
    // ================= Purchases =================
    {
      page: 'Purchases',
      displayName: 'المشتريات',
      emoji: '🛒',
      selected: false,
      features: [
        {
          key: 'PurchaseRequests',
          displayName: 'طلبات الشراء',
          selected: false,
        },
        { key: 'PurchaseOrders', displayName: 'أوامر الشراء', selected: false },
        { key: 'PriceQuotes', displayName: 'عروض الأسعار', selected: false },
      ],
    },

    // ================= Stores =================
    {
      page: 'Stores',
      displayName: 'المخازن',
      emoji: '🏬',
      selected: false,
      features: [
        { key: 'ReceiveVouchers', displayName: 'إذن استلام', selected: false },
        { key: 'IssueRequests', displayName: 'طلب صرف', selected: false },
        { key: 'IssueVouchers', displayName: 'إذن صرف', selected: false },
        { key: 'StockCounts', displayName: 'جرد المخزون', selected: false },
      ],
    },
    // ================= Sales =================
    {
      page: 'Sales',
      displayName: 'المبيعات',
      emoji: '🛍️',
      selected: false,
      features: [
        {
          key: 'PriceQuotations',
          displayName: 'عروض الأسعار',
          selected: false,
        },
        {
          key: 'SalesInvoices',
          displayName: 'فواتير المبيعات',
          selected: false,
        },
        { key: 'SalesReturn', displayName: 'المرتجع', selected: false },
      ],
    },
    // ================= Manufacturing =================
    {
      page: 'Manufacturing',
      displayName: 'التصنيع',
      emoji: '🏭',
      selected: false,
      features: [
        {
          key: 'ManufacturingSettings',
          displayName: 'إعدادات التصنيع',
          selected: false,
        },
        {
          key: 'ManufacturingOrders',
          displayName: 'أوامر التصنيع',
          selected: false,
        },
        {
          key: 'Manufacturingroccess',
          displayName: 'عمليات الإنتاج',
          selected: false,
        },
      ],
    },

    // ================= Finance =================
    {
      page: 'FinanceManagment',
      emoji: '💰',
      displayName: 'الإدارة المالية',
      selected: false,
      features: [
        { key: 'TreasuryIndex', displayName: 'حركة الخزينة', selected: false },

        { key: 'AddNotice', displayName: 'إشعار إضافة', selected: false },
        { key: 'DeductNotice', displayName: 'إشعار خصم', selected: false },
        { key: 'JournalEntries', displayName: 'قيود اليومية', selected: false },
      ],
    },

    // ================= HR =================
    {
      page: 'HRManagment',
      emoji: '👥',
      displayName: 'الموارد البشرية',
      selected: false,
      features: [
        { key: 'StaffList', displayName: 'قائمة الموظفين', selected: false },

        {
          key: 'DepartmentAdmin',
          displayName: 'إدارة الأقسام',
          selected: false,
        },
        { key: 'JobManagement', displayName: 'إدارة الوظائف', selected: false },

        { key: 'Attendance', displayName: 'الحضور والانصراف', selected: false },
        { key: 'Penalties', displayName: 'الجزاءات', selected: false },
        { key: 'Vacations', displayName: 'الإجازات', selected: false },
      ],
    },
    {
      page: 'CRM',
      emoji: '📞',
      displayName: 'إدارة العملاء',
      selected: false,
      features: [
        { key: 'Leads', displayName: 'العملاء المحتملين', selected: false },
        { key: 'Meetings', displayName: 'الاجتماعات', selected: false },
        { key: 'Calls', displayName: 'المكالمات', selected: false },
        { key: 'FollowUps', displayName: 'المتابعات', selected: false },
      ],
    },

    // ================= Settings =================
    {
      page: 'Settings',
      emoji: '⚙️',
      displayName: 'الإعدادات',
      selected: false,
      features: [
        {
          key: 'Suppliers',
          displayName: 'الموردين',
          selected: false,
        },
        {
          key: 'Customers',
          displayName: 'العملاء',
          selected: false,
        },
        {
          key: 'MainGroups',
          displayName: 'المجموعات الرئيسية',
          selected: false,
        },
        { key: 'ItemGroups', displayName: 'مجموعات الأصناف', selected: false },
        { key: 'Units', displayName: 'الوحدات', selected: false },
        { key: 'Items', displayName: 'الأصناف', selected: false },
        { key: 'StoreTypes', displayName: 'أنواع المخازن', selected: false },
        { key: 'Stores', displayName: 'المخازن', selected: false },
        { key: 'AccountTree', displayName: 'شجرة الحسابات', selected: false },
        {
          key: 'CostCenterTree',
          displayName: 'شجرة مراكز التكلفة',
          selected: false,
        },
        { key: 'Treasuries', displayName: 'الخزائن', selected: false },
        { key: 'Banks', displayName: 'البنوك', selected: false },
        { key: 'FiscalYears', displayName: 'السنة المالية', selected: false },
        {
          key: 'PermissionsManagement',
          displayName: 'إدارة الصلاحيات',
          selected: false,
        },
      ],
    },
    {
      page: 'Full Access',
      emoji: '👑',
      displayName: 'التحكم الكامل بالنظام',
      selected: false,
      features: [
        {
          key: 'FullAccess',
          displayName: 'التحكم الكامل بالنظام',
          selected: false,
        },
      ],
    },
  ];

  constructor(
    private staffService: HrService,
    private messageService: MessageService,
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.staffService.getAllUsers().subscribe({
      next: (data: any) => {
        this.users = data.result;
        console.log(this.users);
      },
    });
  }

  loadUserPermissions(): void {
    if (!this.selectedUserId) return;

    this.staffService
      .getUserFeatures(this.selectedUserId)
      .subscribe((res: any) => {
        const features = res.result ?? [];

        this.permissionTree.forEach((p) => {
          p.selected = false;
          p.features.forEach((f) => (f.selected = false));
        });

        this.permissionTree.forEach((page) => {
          page.features.forEach((feature) => {
            if (features.includes(feature.key)) {
              feature.selected = true;
              page.selected = true;
            }
          });
        });
      });
  }

  togglePage(page: any): void {
    page.features.forEach((f: any) => (f.selected = page.selected));
  }

  addPermissions(): void {
    const allExceptFull = this.permissionTree
      .flatMap((p) => p.features)
      .filter((f) => f.key !== 'FullAccess');

    const isAllExceptFullSelected =
      allExceptFull.length > 0 && allExceptFull.every((f) => f.selected);

    if (isAllExceptFullSelected) {
      this.permissionTree.forEach((p) => {
        p.selected = false;
        p.features.forEach((f) => {
          f.selected = f.key === 'FullAccess';
        });
      });

      this.messageService.add({
        severity: 'info',
        summary: 'تحويل تلقائي',
        detail:
          'تم اختيار جميع الصلاحيات، لذلك تم تفعيل التحكم الكامل (Full Access) تلقائيًا.',
      });
      return;
    }

    const features = this.permissionTree
      .flatMap((p) => p.features)
      .filter((f) => f.selected)
      .map((f) => f.key);

    if (features.length === 0) {
      this.messageService.add({
        severity: 'warn',
        summary: 'تنبيه',
        detail: 'يجب اختيار صلاحية واحدة على الأقل',
      });
      return;
    }

    const hasFullAccess = features.includes('FullAccess');

    const pages = this.permissionTree
      .filter((p) => p.features.some((f) => f.selected))
      .map((p) => p.displayName);

    Swal.fire({
      icon: hasFullAccess ? 'warning' : 'question',
      title: hasFullAccess ? 'تحذير هام' : 'تأكيد الصلاحيات',
      html: hasFullAccess
        ? `
        <p>أنت على وشك منح <b>تحكم كامل بالنظام</b> لهذا المستخدم.</p>
        <p class="text-danger fw-bold">
          سيتمكن من الدخول إلى جميع الصفحات والوظائف.
        </p>
        <p>هل أنت متأكد؟</p>
      `
        : `
        <p>المستخدم سيتمكن من الوصول إلى الصفحات التالية:</p>
        <ul style="text-align:right">
          ${pages.map((p) => `<li>📌 ${p}</li>`).join('')}
        </ul>
        <p class="fw-bold">هل أنت متأكد من الحفظ؟</p>
      `,
      showCancelButton: true,
      confirmButtonText: 'تأكيد',
      cancelButtonText: 'إلغاء',
      confirmButtonColor: hasFullAccess ? '#d33' : undefined,
    }).then((result) => {
      if (!result.isConfirmed) return;

      this.staffService
        .addFeatures(this.selectedUserId, features)
        .subscribe(() => {
          this.messageService.add({
            severity: 'success',
            summary: 'نجاح',
            detail: 'تم تحديث الصلاحيات بنجاح',
          });
        });
    });
  }

  getSelectedCount(page: any): number {
    return page.features.filter((f: any) => f.selected).length;
  }
  onFeatureChange(page: any): void {
    const selectedCount = page.features.filter((f: any) => f.selected).length;
    page.selected = selectedCount === page.features.length;
  }
}
