import { Injectable } from '@angular/core';
import { MenuSidebarItem } from '../models/MenuSidebarItem';

@Injectable({
  providedIn: 'root',
})
export class MenuService {
  menus: MenuSidebarItem[] = [
    {
      displayName: 'إدارة الشركة',
      icon: 'fa-solid fa-building',
      route: '/dashboard',
      pageName: 'Company',
      isGroup: false,
    },
    {
      displayName: 'المشتريات',
      icon: 'fa-solid fa-boxes-stacked',
      isGroup: false,
      pageName: 'Purchases',
      route: '/purchases',
    },
    {
      displayName: 'المخازن',
      icon: 'fa-solid fa-warehouse',
      isGroup: false,
      pageName: 'Inventory',
      route: '/inventory',
    },
    {
      displayName: 'المبيعات',
      icon: 'fa-solid fa-chart-line',
      isGroup: false,
      pageName: 'Sales',
      route: '/sales',
    },
    {
      displayName: 'التصنيع',
      icon: 'fa-solid fa-industry',
      isGroup: false,
      pageName: 'Manufacturing',
      route: '/manufacturing',
    },
    {
      displayName: 'الإدارة المالية',
      icon: 'fa-solid fa-money-bill-trend-up',
      isGroup: false,
      pageName: 'Finance',
      route: '/fin-tree',
    },
    {
      displayName: 'الموارد البشرية',
      icon: 'fa-solid fa-users-gear',
      isGroup: false,
      pageName: 'HR',
      route: '/hr',
    },
    {
      displayName: 'المشاريع',
      icon: 'fa-solid fa-briefcase',
      isGroup: false,
      route: '/projects/project-managment',
      pageName: 'ProjectManagment',
      subMenus: [
        {
          displayName: 'المشاريع الفنية',
          icon: 'fa-solid fa-circle',
          route: '/projects/project-managment',
          pageName: 'projects',
        },
        {
          displayName: 'الحملات الإعلانية',
          icon: 'fa-solid fa-circle',
          route: '/projects/campaigns',
          pageName: 'campaigns',
        },
      ],
    },
    {
      displayName: 'علاقات العملاء',
      icon: 'fa-solid fa-users',
      isGroup: false,
      pageName: 'CRM',
      route: '/crm',
    },
    {
      displayName: 'إدارة المهام',
      icon: 'fa-solid fa-list-check',
      route: '/task-mangment/tasks',
      pageName: 'TaskManagement',
      isGroup: false,
    },
    {
      displayName: 'التقارير',
      icon: 'fa-solid fa-file-invoice',
      route: '/reports',
      pageName: 'Reports',
      isGroup: false,
    },
    {
      displayName: 'إعدادات النظام',
      icon: 'fa-solid fa-gears',
      isGroup: false,
      pageName: 'Settings',
      route: '/system-settings',
    },
  ];

  getFilteredMenus(): MenuSidebarItem[] {
    const pagesStr = sessionStorage.getItem('pages') ?? '';
    const allowedPages = pagesStr
      .split(',')
      .map((p) => p.trim())
      .filter(Boolean);
    const allowedSet = new Set(allowedPages);

    const filterRecursive = (items: MenuSidebarItem[]): MenuSidebarItem[] => {
      return (items || [])
        .map((menu) => {
          const filteredChildren = menu.subMenus?.length
            ? filterRecursive(menu.subMenus)
            : undefined;

          const hasPage = !!menu.pageName && allowedSet.has(menu.pageName);
          const hasChildren = !!filteredChildren && filteredChildren.length > 0;

          if (!hasPage && !hasChildren) return null;

          return {
            ...menu,
            ...(hasChildren ? { subMenus: filteredChildren } : {}),
          } as MenuSidebarItem;
        })
        .filter((x): x is MenuSidebarItem => x !== null);
    };

    return filterRecursive(this.menus);
  }

  flattenMenuLevels(menuList: MenuSidebarItem[]): MenuSidebarItem[] {
    return menuList.map((menu) => {
      let flatChildren: MenuSidebarItem[] = [];
      if (menu.subMenus && menu.subMenus.length > 0) {
        function collectChildren(items: MenuSidebarItem[]) {
          for (const item of items) {
            const { subMenus, ...rest } = item;
            if (item.route) {
              flatChildren.push({ ...rest, route: item.route, subMenus: [] });
            }

            if (subMenus && subMenus.length > 0) {
              collectChildren(subMenus);
            }
          }
        }
        collectChildren(menu.subMenus);
      }

      return {
        ...menu,
        subMenus: flatChildren.length > 0 ? flatChildren : [],
      };
    });
  }
}
