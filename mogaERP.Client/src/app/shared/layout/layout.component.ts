import {
  Component,
  ElementRef,
  EventEmitter,
  HostListener,
  OnDestroy,
  OnInit,
  Output,
  ViewChild,
} from '@angular/core';
import { Router, NavigationEnd } from '@angular/router';
import { filter, Subject, takeUntil } from 'rxjs';
import { MenuService } from '../../core/services/menu.service';
import { HrService } from '../../core/services/hr.service';
import { environment } from '../../../env/environment';
import { animate, style, transition, trigger } from '@angular/animations';
import { NotificationsService } from '../../core/services/notification.service';
import Swal from 'sweetalert2';
import { AuthService } from '../../auth/auth.service';
declare var bootstrap: any;

@Component({
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.css',
  animations: [
    trigger('dropdownAnimation', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(-10px)' }),
        animate(
          '150ms ease-out',
          style({ opacity: 1, transform: 'translateY(0)' }),
        ),
      ]),
      transition(':leave', [
        animate(
          '120ms ease-in',
          style({ opacity: 0, transform: 'translateY(-10px)' }),
        ),
      ]),
    ]),
  ],
})
export class LayoutComponent implements OnInit, OnDestroy {
  userId!: string;
  userName!: string;
  userData!: any;
  //
  routeNow: string = '';
  currentDate: string = '';
  menusList!: any;
  isCollapsed: boolean = false;
  activeMenu: string | null = null;
  activeChildMenu: string | null = null;
  activeSubMenu: string = '';
  activeRoute: string = '';
  permissions: { [key: string]: boolean } = {};
  RoleName: string | null = null;
  @Output() sidebarToggled = new EventEmitter<boolean>();
  @ViewChild('notificationWrapper') notificationWrapper!: ElementRef;
  private destroy$ = new Subject<void>();
  // allNotifications = [
  //   { text: 'طلب جديد من عميل: أحمد محمد', time: 'منذ 5 دقائق' },
  //   { text: 'تمت الموافقة على الفاتورة رقم #1023', time: 'منذ ساعة' },
  //   { text: 'تعليق جديد على مهمة "تقرير المبيعات"', time: 'منذ 3 ساعات' },
  //   { text: 'إشعار تجربة آخر', time: 'منذ يوم' },
  // ];
  //
  // showNotifications = false;
  // showAllModal = false;
  // notifications: any[] = [];
  // unreadCount = 0;
  //
  unreadCount: number = 0;
  notifications: any[] = [];
  allNotifications: any[] = [];
  showNotifications = false;
  showAllModal = false;

  constructor(
    private router: Router,
    private menuService: MenuService,
    private hrService: HrService,
    private notificationsService: NotificationsService,
    private authService: AuthService,
  ) {
    this.menusList = this.menuService.getFilteredMenus();
    this.userId = sessionStorage.getItem('userId')!;
    this.userName = sessionStorage.getItem('fullName')!;
    this.getUserData();
  }

  ngOnInit() {
    this.RoleName = sessionStorage.getItem('role');
    this.setCurrentDate();

    this.router.events.subscribe((event) => {});
    this.router.events
      .pipe(filter((event) => event instanceof NavigationEnd))
      .subscribe(() => {
        this.setActiveMenuBasedOnRoute();
      });

    this.setActiveMenuBasedOnRoute();
    this.initializeNotifications();
  }

  private initializeNotifications(): void {
    setTimeout(() => {
      const userId = sessionStorage.getItem('userId');
      if (!userId) {
        console.error('❌ User ID not found in sessionStorage');
        return;
      }

      console.log('🔵 Initializing notifications for user:', userId);

      this.notificationsService.startConnection();

      this.notificationsService.unreadCount$
        .pipe(takeUntil(this.destroy$))
        .subscribe((count) => {
          console.log('🔵 Unread count updated in UI:', count);
          this.unreadCount = count;
        });

      this.notificationsService.notifications$
        .pipe(takeUntil(this.destroy$))
        .subscribe((list) => {
          console.log(
            '🔵 Notifications list updated in UI:',
            list.length,
            'items',
          );
          this.notifications = list;
          this.allNotifications = list;
          console.log('🔵 All notifications:', this.allNotifications);
        });
    }, 100);
  }

  openNotification(n: any) {
    if (!n.isRead) {
      this.notificationsService.markAsRead(n.id);
    }

    if (n.url) {
      this.router.navigate([n.url]);
      this.showNotifications = false;
    }
  }
  markAllNotificationsAsRead() {
    this.notificationsService.markAllAsRead();
  }

  getUserData() {
    this.hrService.getEmployeeDataByUserId(this.userId).subscribe({
      next: (res: any) => {
        this.userData = res.result;
        console.log(this.userData);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }

  setActiveMenuBasedOnRoute() {
    const currentRoute = this.router.url;
    this.activeMenu = null;
    this.activeChildMenu = null;
    for (const main of this.menusList) {
      if (main.route && currentRoute.includes(main.route)) {
        this.activeMenu = main.displayName;
      }
      if (main.subMenus) {
        for (const child of main.subMenus) {
          if (child.route && currentRoute.includes(child.route)) {
            this.activeMenu = main.displayName;
            this.activeChildMenu = child.displayName;
            return;
          }
          if (child.subMenus) {
            for (const subChild of child.subMenus) {
              if (subChild.route && currentRoute.includes(subChild.route)) {
                this.activeMenu = main.displayName;
                this.activeChildMenu = child.displayName;
                return;
              }
            }
          }
        }
      }
    }
  }

  toggleMainMenu(menu: string) {
    this.activeMenu = this.activeMenu === menu ? null : menu;
    this.activeChildMenu = null;
  }

  toggleChildMenu(childMenu: string) {
    this.activeChildMenu =
      this.activeChildMenu === childMenu ? null : childMenu;
  }

  toggleSidebar() {
    this.isCollapsed = !this.isCollapsed;
    this.sidebarToggled.emit(this.isCollapsed);
    console.log('isCollapsed:', this.isCollapsed);
  }

  setCurrentDate(): void {
    const today = new Date();
    const day = today.getDate();
    const month = today.toLocaleString('ar-EG', { month: 'short' });
    const weekday = today.toLocaleString('ar-EG', { weekday: 'short' });
    this.currentDate = `اليوم، ${weekday} ${day} ${month}`;
  }

  // getArabicRouteName(url: string): string {
  //   let path = url;
  //   try {
  //     if (url.includes('://')) {
  //       const urlObj = new URL(url);
  //       path = urlObj.pathname;
  //     }
  //     path = path.split('?')[0].split('#')[0];
  //     path = path.startsWith('/') ? path : `/${path}`;
  //     path = path.endsWith('/') ? path.slice(0, -1) : path;
  //   } catch (e) {
  //     console.error('Invalid URL format:', url);
  //   }
  //   const doctorsDynamicRoutePattern = /^\/settings\/doctors\/\d+$/;
  //   if (doctorsDynamicRoutePattern.test(path)) {
  //     return 'إعدادات الشركة';
  //   }
  //   switch (path) {
  //     case '/':
  //     case '/dashboard':
  //       return 'لوحة البيانات';
  //     case '/staff/list':
  //       return 'إدارة الموظفين';
  //     case '/staff/add':
  //       return 'إضافة موظف';
  //     case 'staff/department-admin':
  //       return 'إدارة الأقسام';
  //     case '/staff/job-levels':
  //       return 'إدارة المستويات الوظيفية';
  //     case '/staff/job-classification':
  //       return 'إدارة التصنيف الوظيفي';
  //     case '/staff/job-management':
  //       return 'إدارة الوظائف';
  //     case '/reports':
  //       return 'التقارير';
  //     case '/settings/doctors':
  //       return 'إعدادات الأطباء';
  //     case '/settings/doctors-list':
  //       return 'إدارة الأطباء';
  //     case '/settings/medical-services-list':
  //       return 'إدارة الخدمات الطبية';
  //     case '/settings/medical-departments-list':
  //       return 'إدارة الأقسام';
  //     case '/settings/account-tree':
  //       return 'شجرة الحسابات'
  //     case 'settings/cost-center-tree':
  //       return 'مراكز التكلفة'
  //     case 'fin-tree/year-fin-settings':
  //       return 'إعدادات السنة المالية'
  //     case '/staff/progression':
  //       return 'إدارة التدرج الوظيفي';
  //     case '/staff/classification':
  //       return 'إدارة التصنيف الوظيفي';
  //     case '/insurance/insurance-list':
  //       return 'إدارة التأمينات';
  //     case '/insurance/add-insurance':
  //       return 'إضافة وكيل تأمين';
  //     case '/system-settings/stores-settings/main-groups':
  //       return 'المجموعات الرئيسية';
  //     case '/system-settings/stores-settings/items-group':
  //       return 'مجموعة الأصناف';
  //     case '/system-settings/stores-settings/items':
  //       return 'الأصناف';
  //     case '/system-settings/stores-settings/items-units':
  //       return 'وحدات الأصناف';
  //     case '/system-settings/providers':
  //       return 'الموردين';
  //     case '/system-settings/customers':
  //       return 'العملاء';
  //     case '/system-settings/boxes':
  //       return 'الخزائن';
  //     case '/system-settings/banks':
  //       return 'البنوك';
  //     case '/system-settings/accounts':
  //       return 'الحسابات العامة';
  //     case '/fin-tree/add-items':
  //       return 'أذون الإستلام';
  //     case '/fin-tree/issue-items':
  //       return 'أذون الصرف';
  //     case '/fin-tree/issue-request':
  //       return 'طلبات الصرف';
  //     case '/fin-tree/fetch-inventory':
  //       return 'جرد المخازن';
  //     case '/fin-tree/treasury':
  //       return 'حركة الخزينة';
  //     case '/fin-tree/treasury/supply-receipt':
  //       return 'إيصال توريد';
  //     case '/fin-tree/treasury/exchange-permission':
  //       return 'إذن صرف نقدي';
  //     case '/fin-tree/bank':
  //       return 'حركة البنوك';
  //     case '/fin-tree/bank/add-notice':
  //       return 'إشعار إضافة';
  //     case '/fin-tree/bank/discount-notice':
  //       return 'إشعار خصم';
  //     case '/fin-tree/restrictions':
  //       return 'قيود اليومية';
  //     case '/fin-tree/purchase-order':
  //       return 'أوامر توريد';
  //     case '/purchases/purchase-request':
  //       return 'طلبات الشراء';
  //     case '/purchases/price-quotations':
  //       return 'عروض الأسعار';
  //     case '/purchases/purchase-order':
  //       return 'أوامر توريد';
  //     default:
  //       console.warn('No matching route found for:', path);
  //       return 'Infinity ERP';
  //   }
  // }

  logout() {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#3D5DA7',
      cancelButtonColor: '#ED3B93',
      confirmButtonText: 'نعم',
      cancelButtonText: 'لا',
    }).then((result) => {
      if (result.isConfirmed) {
        this.authService.logout();
        this.router.navigate(['/login']);
      }
    });
  }

  getImageUrl(imagePath: string): string {
    return `${environment.baseUrlForMedia}${imagePath}`;
  }

  toggleNotifications() {
    this.showNotifications = !this.showNotifications;
  }

  openAllNotifications() {
    const modal = new bootstrap.Modal(
      document.getElementById('notificationModal')!,
    );
    modal.show();
  }

  closeAllModal() {
    this.showAllModal = false;
  }

  @HostListener('document:click', ['$event'])
  onClickOutside(event: Event) {
    if (
      this.showNotifications &&
      this.notificationWrapper &&
      !this.notificationWrapper.nativeElement.contains(event.target)
    ) {
      this.showNotifications = false;
    }
  }
  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
    this.notificationsService.stopConnection();
  }
  moveSidebar() {
    this.sidebarToggled.emit(this.isCollapsed);
  }
}
