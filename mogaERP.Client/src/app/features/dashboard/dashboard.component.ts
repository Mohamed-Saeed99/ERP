import { Component } from '@angular/core';
import { Chart } from 'angular-highcharts';
import { DashboardService } from '../../core/services/dashboard.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent {
  // finStatChart!: Chart;
  // projectsChart!: Chart;
  // expensesByTypeChart!: Chart;
  cashFlowChart!: Chart;
  profitGrowthChart!: Chart;
  receivablePayableChart!: Chart;
  expenseBreakdownChart!: Chart;
  revenuesByDeptChart!: Chart;
  clientGrowthChart!: Chart;
  profitBreakdownChart!: Chart;
  ///
  totalRevenues: number = 0;
  totalExpenses: number = 0;
  expensesPercentage: number = 0;
  netProfit: number = 0;
  revenueToExpenseRatio: string = '0 : 1';
  totalProfitMargin: number = 0;
  //Manufacturing Orders Count
  manufacturingOrdersCount: number = 0;
  //Customers Count
  customersCount: number = 0;
  clientGrowthData: number[] = [];

  revenueBreakdownChart: any;

  totalReceivable: number = 0;
  totalPayable: number = 0;
  currentCashBalance: number = 0;
  nextMonthBalance: number = 0;

  topCustomers: any[] = [];

  alerts: any[] = [];
  //
  topClients = [
    {
      name: 'شركة ABC',
      projects: 5,
      revenue: 120000,
      image: 'assets/client1.png',
    },
    {
      name: 'مؤسسة XYZ',
      projects: 3,
      revenue: 80000,
      image: 'assets/client2.png',
    },
    {
      name: 'عميل خاص',
      projects: 2,
      revenue: 45000,
      image: 'assets/client3.png',
    },
  ];

  topEmployees = [
    {
      name: 'أحمد علي',
      role: 'مطور ويب',
      projects: 10,
      image: 'assets/emp1.png',
    },
    {
      name: 'سارة محمد',
      role: 'مصممة UI/UX',
      projects: 8,
      image: 'assets/emp2.png',
    },
    {
      name: 'محمود حسن',
      role: 'مسوق رقمي',
      projects: 6,
      image: 'assets/emp3.png',
    },
  ];

  lastProjects = [
    { name: 'موقع شركة ABC', status: 'مكتمل' },
    { name: 'تطبيق XYZ', status: 'جاري' },
    { name: 'حملة تسويق 2025', status: 'مكتمل' },
  ];
  get textColor(): string {
    return getComputedStyle(document.documentElement)
      .getPropertyValue('--text-color-2')
      .trim();
  }

  constructor(private dashboardService: DashboardService) {}
  ngOnInit(): void {
    this.loadExpenseBreakdown();
    this.loadRevenueDetails();
    this.renderClientGrowthChart();
    this.loadAndRenderProfitGrowthChart();
    this.loadReceivablePayable();
    this.loadProfitBreakdown();
    this.loadTotalRevenues();
    this.loadTotalExpenses();
    this.loadExpensesPercentage();
    this.updateRevenueToExpenseRatio();
    this.loadRevenueDetails();
    this.loadCashFlowData();
    this.loadTotalProfitMargin();
    this.loadManufacturingOrdersCount();
    this.loadCustomersCount();
    this.loadClientsGrowth();
    this.loadCurrentCashBalance();
    this.loadTopCustomers();
    this.loadFinancialAlerts();
    this.loadNextMonthBalance();
  }

  // renderFinancialChart() {
  //   this.finStatChart = new Chart({
  //     chart: {
  //       type: 'pie',
  //       renderTo: 'fin-stat',
  //       height: '100%',
  //       width: undefined,
  //       style: { fontFamily: 'Tajawal' },
  //       backgroundColor: 'transparent',
  //       borderWidth: 0,
  //       borderColor: 'black',
  //     },
  //     title: {
  //       useHTML: true,
  //       text: 'الوضع المالي<br><span style="font-size:24px; font-weight:bold; color:#3D5DA7">30K</span>',
  //       align: 'center',
  //       verticalAlign: 'middle',
  //       y: 10,
  //       style: { fontSize: '16px', fontWeight: 'bold', color: '#0d6efd' }
  //     },
  //     tooltip: { enabled: false },
  //     accessibility: { enabled: false },
  //     credits: { enabled: false },
  //     plotOptions: {
  //       pie: {
  //         innerSize: '70%',
  //         dataLabels: { enabled: false }
  //       }
  //     },
  //     legend: {
  //       align: 'center',
  //       verticalAlign: 'bottom',
  //       layout: 'horizontal',
  //       itemStyle: {
  //         fontSize: '14px',
  //         fontWeight: 'bold'
  //       },
  //       // labelFormatter: function () {
  //       //   if (this.name === 'إيرادات') {
  //       //     return 'إيرادات (أخضر)';
  //       //   }
  //       //   if (this.name === 'مصروفات') {
  //       //     return 'مصروفات (أحمر)';
  //       //   }
  //       //   return this.name;
  //       // }
  //     },

  //     series: [
  //       {
  //         type: 'pie',
  //         data: [
  //           { name: 'Profits', y: 20000, color: '#34C759' },
  //           { name: 'Expenses', y: 10000, color: '#FF3B30' }
  //         ]
  //       }
  //     ]
  //   });
  // }

  // renderProjectsChart() {
  //   this.projectsChart = new Chart({
  //     chart: {
  //       type: 'pie',
  //       renderTo: 'projects-stat',
  //       height: '100%',
  //       width: undefined,
  //       style: { fontFamily: 'Tajawal' },
  //       backgroundColor: 'transparent',

  //     },
  //     title: {
  //       useHTML: true,
  //       text: 'عدد المشاريع<br><span style="font-size:24px; font-weight:bold; color:#3D5DA7">300</span>',
  //       align: 'center',
  //       verticalAlign: 'middle',
  //       y: 10,
  //       style: { fontSize: '16px', fontWeight: 'bold', color: '#0d6efd' }
  //     },
  //     tooltip: { enabled: false },
  //     accessibility: { enabled: false },
  //     credits: { enabled: false },
  //     plotOptions: {
  //       pie: {
  //         innerSize: '70%',
  //         dataLabels: { enabled: false }
  //       }
  //     },
  //     legend: {
  //       align: 'right',
  //       verticalAlign: 'middle',
  //       layout: 'vertical'
  //     },
  //     series: [
  //       {
  //         type: 'pie',
  //         data: [
  //           { name: 'Completed', y: 2500, color: '#34C759' },
  //           { name: 'Closed', y: 500, color: '#FF3B30' }
  //         ]
  //       }
  //     ]
  //   });
  // }

  renderCashFlowChart(months: string[], incomes: number[], expenses: number[]) {
    const primaryColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--main-color')
      .trim();
    const secondaryColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--second-color')
      .trim();

    this.cashFlowChart = new Chart({
      chart: {
        type: 'areaspline',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'تحليل التدفق النقدي',
        style: {
          color: 'var(--text-color-2)',
          fontSize: '22px',
          fontWeight: 'bold',
        },
      },
      xAxis: {
        categories: months,
        labels: { style: { color: this.textColor, fontSize: '13px' } },
      },
      yAxis: {
        title: { text: 'القيمة (بالألف)', style: { color: this.textColor } },
        labels: { style: { color: this.textColor, fontSize: '12px' } },
      },
      tooltip: {
        shared: true,
        backgroundColor: 'white',
        borderRadius: 10,
      },
      plotOptions: {
        areaspline: { fillOpacity: 0.4, marker: { radius: 4 }, lineWidth: 2 },
      },
      series: [
        {
          name: 'الإيرادات',
          data: incomes,
          type: 'areaspline',
          color: primaryColor,
        },
        {
          name: 'المصروفات',
          data: expenses.map((e) => Math.abs(e)),
          type: 'areaspline',
          color: secondaryColor,
        },
      ],
      legend: {
        align: 'center',
        verticalAlign: 'bottom',
        itemStyle: { color: this.textColor, fontSize: '13px' },
      },
      credits: { enabled: false },
    });
  }

  renderExpenseBreakdownChart(categories: string[], data: number[]) {
    const mainColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--main-color')
      .trim();
    const secondColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--second-color')
      .trim();

    this.expenseBreakdownChart = new Chart({
      chart: {
        type: 'pie',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'تفاصيل المصروفات',
        style: {
          color: 'var(--text-color-2)',
          fontSize: '22px',
          fontWeight: 'bold',
        },
      },
      tooltip: {
        pointFormat: '<b>{point.percentage:.1f}%</b> ({point.y} ألف جنيه)',
        backgroundColor: 'white',
        borderColor: secondColor,
        borderRadius: 10,
        style: { color: this.textColor, fontSize: '13px' },
      },
      plotOptions: {
        pie: {
          // نخلي المخطط يكبر جوه الـ container ويتوسط
          size: '60%', // يملأ تقريبًا كل مساحة الـ container
          center: ['50%', '50%'],
        },
      },
      legend: {
        align: 'center',
        verticalAlign: 'bottom',
        itemStyle: { color: this.textColor, fontSize: '13px' },
      },
      series: [
        {
          name: 'النسبة من المصروفات',
          type: 'pie',
          colors: [
            mainColor,
            secondColor,
            '#4B7BEC',
            '#A3A1FB',
            '#FDD835',
            '#F76C6C',
          ],
          data: categories.map((name, i) => ({
            name,
            y: data[i],
          })),
        },
      ],
      credits: { enabled: false },
    });
  }

  // renderExpensesByTypeChart() {
  //   this.expensesByTypeChart = new Chart({
  //     chart: {
  //       type: 'pie',
  //       height: '100%',
  //       width: undefined,
  //       style: { fontFamily: 'Tajawal' },
  //       backgroundColor: 'transparent',

  //     },
  //     title: { text: 'المصروفات حسب النوع' },
  //     accessibility: { enabled: false },
  //     tooltip: {
  //       pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
  //     },
  //     plotOptions: {
  //       pie: {
  //         allowPointSelect: true,
  //         cursor: 'pointer',
  //         dataLabels: {
  //           enabled: true,
  //           format: '<b>{point.name}</b>: {point.percentage:.1f} %'
  //         }
  //       }
  //     },
  //     series: [
  //       {
  //         name: 'المصروفات',
  //         type: 'pie',
  //         data: [
  //           { name: 'رواتب', y: 45 },
  //           { name: 'تسويق', y: 25 },
  //           { name: 'صيانة', y: 15 },
  //           { name: 'مصاريف مكتبية', y: 10 },
  //           { name: 'أخرى', y: 5 }
  //         ]
  //       }
  //     ],
  //     credits: { enabled: false }
  //   });
  // } revenuesByDeptChart

  loadRevenueDetails() {
    this.dashboardService.getRevenueDetails().subscribe((res) => {
      if (res && res.result?.accounts?.length) {
        console.log('Revenue Details:', res);
        this.renderRevenueBreakdownChart(
          res.result.accounts.map((a: { accountName: any }) => a.accountName),
          res.result.accounts.map((a: { total: any }) => a.total),
        );
      }
    });
  }

  renderRevenueBreakdownChart(categories: string[], data: number[]) {
    const mainColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--main-color')
      .trim();
    const secondColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--second-color')
      .trim();

    this.revenueBreakdownChart = new Chart({
      chart: {
        type: 'pie',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'تفاصيل الإيرادات',
        style: {
          color: 'var(--text-color-2)',
          fontSize: '22px',
          fontWeight: 'bold',
        },
      },
      tooltip: {
        pointFormat: '<b>{point.percentage:.1f}%</b> ({point.y} جنيه)',
        backgroundColor: 'white',
        borderColor: secondColor,
        borderRadius: 10,
        style: { color: this.textColor, fontSize: '13px' },
      },
      plotOptions: {
        pie: {
          allowPointSelect: true,
          cursor: 'pointer',
          innerSize: '60%',
          dataLabels: {
            enabled: true,
            format: '<b>{point.name}</b><br>{point.percentage:.1f} %',
            distance: 20,
            style: { color: this.textColor, fontSize: '13px' },
          },
          borderWidth: 0,
          showInLegend: true,
        },
      },
      legend: {
        align: 'center',
        verticalAlign: 'bottom',
        itemStyle: { color: this.textColor, fontSize: '13px' },
      },
      series: [
        {
          name: 'النسبة من الإيرادات',
          type: 'pie',
          colors: [
            mainColor,
            secondColor,
            '#4B7BEC',
            '#A3A1FB',
            '#FDD835',
            '#F76C6C',
          ],
          data: categories.map((name, i) => ({
            name,
            y: Math.abs(data[i]),
            color: data[i] < 0 ? '#F76C6C' : mainColor,
          })),
        },
      ],

      credits: { enabled: false },
    });
  }

  renderClientGrowthChart() {
    this.clientGrowthChart = new Chart({
      chart: {
        type: 'area',
        style: { fontFamily: 'Tajawal' },
        backgroundColor: 'transparent',
      },

      title: {
        text: 'نمو العملاء خلال العام',

        style: {
          color: 'var(--text-color-2)',
          fontSize: '22px',
          fontWeight: 'bold',
        },
      },
      accessibility: { enabled: false },
      xAxis: {
        categories: [
          'يناير',
          'فبراير',
          'مارس',
          'أبريل',
          'مايو',
          'يونيو',
          'يوليو',
          'أغسطس',
          'سبتمبر',
          'أكتوبر',
          'نوفمبر',
          'ديسمبر',
        ],
        tickmarkPlacement: 'on',
        labels: { style: { color: this.textColor, fontSize: '13px' } },
      },
      yAxis: {
        title: {
          text: 'عدد العملاء',

          style: { color: this.textColor },
        },
        labels: { style: { color: this.textColor, fontSize: '12px' } },
      },
      tooltip: {
        shared: true,
        valueSuffix: ' عميل',
      },
      plotOptions: {
        area: {
          fillOpacity: 0.5,
          marker: {
            enabled: true,
            radius: 4,
          },
        },
      },
      series: [
        {
          name: 'عدد العملاء',
          type: 'area',
          data: this.clientGrowthData,
          color: '#FAA21A',
        },
      ],
      legend: {
        itemStyle: {
          color: this.textColor,
          fontSize: '13px',
        },
      },
      credits: { enabled: false },
    });
  }
  loadAndRenderProfitGrowthChart() {
    this.dashboardService.getMonthlyCashFlow().subscribe({
      next: (cashFlow: any) => {
        const months = cashFlow.months;
        const monthlyProfits = cashFlow.incomes.map(
          (inc: number, i: number) => inc - cashFlow.expenses[i],
        );

        const mainColor = getComputedStyle(document.documentElement)
          .getPropertyValue('--main-color')
          .trim();
        const whiteColor = '#ccc';
        const gridColor = 'rgba(255,255,255,0.1)';

        this.profitGrowthChart = new Chart({
          chart: {
            type: 'line',
            backgroundColor: 'transparent',
            style: { fontFamily: 'Tajawal' },
          },
          title: {
            text: 'الربح الشهري',
            style: {
              color: 'var(--text-color-2)',
              fontSize: '22px',
              fontWeight: 'bold',
            },
          },
          accessibility: { enabled: false },
          xAxis: {
            categories: months,
            labels: { style: { color: this.textColor, fontSize: '13px' } },
            gridLineColor: gridColor,
          },
          yAxis: {
            title: { text: 'القيمة (جنيه)', style: { color: this.textColor } },
            labels: { style: { color: this.textColor } },
            gridLineColor: gridColor,
          },
          series: [
            {
              name: 'الربح',
              type: 'line',
              data: monthlyProfits,
              color: 'rgb(61, 93, 167)',
            },
          ],
          tooltip: {
            pointFormat: `<b>{point.y:,.0f} جنيه</b>`,
            useHTML: true,
            backgroundColor: 'white',
            borderRadius: 10,
            style: { color: this.textColor },
          },
          legend: {
            itemStyle: {
              color: this.textColor,
              fontSize: '13px',
            },
          },
          credits: { enabled: false },
        });
      },
      error: (err) => console.error('Error fetching monthly cash flow', err),
    });
  }

  loadReceivablePayable() {
    this.dashboardService.getReceivablePayable().subscribe((res) => {
      if (res && res.result?.items?.length) {
        this.renderReceivablePayableChart(res.result.items);
        this.totalReceivable = res.result.totalReceivable;
        this.totalPayable = res.result.totalPayable;
      }
    });
  }

  renderReceivablePayableChart(items: any[]) {
    const mainColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--main-color')
      .trim();
    const secondColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--second-color')
      .trim();

    const categories = items.map((i) => i.accountName);
    const receivable = items.map((i) => (i.balance > 0 ? i.balance : 0));
    const payable = items.map((i) => (i.balance < 0 ? Math.abs(i.balance) : 0));

    this.receivablePayableChart = new Chart({
      chart: {
        type: 'column',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'الذمم المدينة والدائنة',
        style: {
          color: 'var(--text-color-2)',
          fontSize: '22px',
          fontWeight: 'bold',
        },
      },
      xAxis: {
        categories,
        crosshair: true,
        labels: { style: { color: this.textColor, fontSize: '13px' } },
        lineColor: '#2E2E3A',
      },
      yAxis: {
        min: 0,
        title: { text: 'القيمة (بالجنيه)', style: { color: this.textColor } },
        labels: { style: { color: this.textColor, fontSize: '12px' } },
        gridLineColor: '#2E2E3A',
      },
      tooltip: {
        backgroundColor: 'white',
        borderColor: secondColor,
        borderRadius: 10,
        style: { color: this.textColor, fontSize: '13px' },
        headerFormat: '<span style="font-size:13px">{point.key}</span><br/>',
        pointFormat:
          '<span style="color:{series.color}">●</span> {series.name}: <b>{point.y:.0f} جنيه</b><br/>',
        shared: true,
        useHTML: true,
      },
      plotOptions: {
        column: {
          borderRadius: 8,
          pointPadding: 0.15,
          borderWidth: 0,
          dataLabels: {
            enabled: true,
            format: '{point.y:.0f}',
            style: {
              color: this.textColor,
              fontSize: '12px',
              textOutline: 'none',
            },
          },
        },
      },
      series: [
        {
          name: 'الذمم المدينة',
          type: 'column',
          data: receivable,
          color: mainColor,
        },
        {
          name: 'الذمم الدائنة',
          type: 'column',
          data: payable,
          color: secondColor,
        },
      ],
      legend: {
        align: 'center',
        verticalAlign: 'bottom',
        itemStyle: { color: this.textColor, fontSize: '13px' },
      },
      credits: { enabled: false },
    });
  }

  loadProfitBreakdown() {
    this.dashboardService.getNetProfitDetails().subscribe((res) => {
      if (res && res.result?.steps?.length) {
        this.renderProfitBreakdownChart(
          res.result.steps.map((s: { name: string }) => s.name),
          res.result.steps.map((s: { value: number }) => s.value),
        );
      }
    });
  }

  renderProfitBreakdownChart(categories: string[], data: number[]) {
    const mainColor = getComputedStyle(document.documentElement)
      .getPropertyValue('--main-color')
      .trim();
    const lossColor = '#E63946';
    const profitColor = '#4CAF50';

    const cumulative = [];
    let total = 0;

    for (let i = 0; i < categories.length; i++) {
      const stepValue = data[i];
      total += stepValue;
      cumulative.push({
        name: categories[i],
        y: stepValue,
        color: stepValue >= 0 ? profitColor : lossColor,
      });
    }

    if (!categories.includes('صافي الربح')) {
      cumulative.push({ name: 'صافي الربح', y: total, color: mainColor });
    }

    this.profitBreakdownChart = new Chart({
      chart: {
        type: 'column',
        backgroundColor: 'transparent',
        style: { fontFamily: 'Tajawal' },
      },
      title: {
        text: 'تحليل صافي الربح',
        style: {
          color: 'var(--text-color-2)',
          fontSize: '20px',
          fontWeight: 'bold',
        },
      },
      xAxis: {
        type: 'category',
        labels: { style: { color: this.textColor, fontSize: '13px' } },
        lineColor: '#333',
      },
      yAxis: {
        title: { text: 'القيمة (بالجنيه)', style: { color: this.textColor } },
        labels: { style: { color: this.textColor, fontSize: '12px' } },
        gridLineColor: '#2E2E3A',
      },
      tooltip: {
        backgroundColor: 'white',
        borderColor: mainColor,
        borderRadius: 10,
        pointFormat:
          '<span style="color:{point.color}">●</span> <b>{point.name}</b>: {point.y:.0f} جنيه<br/>',
      },
      plotOptions: {
        column: {
          borderRadius: 6,
          dataLabels: {
            enabled: true,
            format: '{point.y:.0f}',
            style: {
              color: this.textColor,
              fontSize: '12px',
              textOutline: 'none',
            },
          },
        },
      },
      series: [{ name: 'الربح/الخسارة', type: 'column', data: cumulative }],
      credits: { enabled: false },
    });
  }

  loadTotalRevenues() {
    this.dashboardService.getTotalRevenues().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.totalRevenues = res.totalRevenues;
          this.updateRevenueToExpenseRatio();
          console.log('Total Revenues:', this.totalRevenues);
          console.log(res);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => {
        console.error('Error loading total revenues', err);
      },
    });
  }
  loadTotalExpenses() {
    this.dashboardService.getTotalExpenses().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.totalExpenses = res.totalExpenses;
          this.updateRevenueToExpenseRatio();
          console.log('Total Expenses:', this.totalExpenses);
          console.log(res);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => {
        console.error('Error loading total expenses', err);
      },
    });
  }

  // نسبة المصروفات إلى الإيرادات
  loadExpensesPercentage() {
    this.dashboardService.getExpensesPercentage().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.expensesPercentage = res.result;
          console.log('Expenses Percentage:', this.expensesPercentage);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => {
        console.error('Error loading expenses percentage', err);
      },
    });
  }

  updateRevenueToExpenseRatio() {
    if (this.totalExpenses > 0) {
      const ratio = this.totalRevenues / this.totalExpenses;
      this.revenueToExpenseRatio = ratio.toFixed(1) + ' : 1';
    } else {
      this.revenueToExpenseRatio = '∞ : 1';
    }
  }

  loadCashFlowData() {
    this.dashboardService.getMonthlyCashFlow().subscribe({
      next: (res) => {
        this.renderCashFlowChart(res.months, res.incomes, res.expenses);
      },
      error: (err) => {
        console.error('Failed to load cash flow', err);
      },
    });
  }

  //هامش الربح
  loadTotalProfitMargin() {
    this.dashboardService.getTotalProfitMargin().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.totalProfitMargin = res.profitMargin;
          console.log('Total Profit Margin:', this.totalProfitMargin);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => {
        console.error('Error loading total profit margin', err);
      },
    });
  }
  // تفاصيل المصروفات

  loadExpenseBreakdown() {
    this.dashboardService.getExpenseBreakdown().subscribe((res) => {
      if (res?.result?.categories?.length) {
        this.renderExpenseBreakdownChart(
          res.result.categories,
          res.result.values,
        );
      }
    });
  }

  // ===================================================== Manufacturing Orders Count ===============================================================
  loadManufacturingOrdersCount() {
    this.dashboardService.getManufacturingOrdersCount().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.manufacturingOrdersCount = res.count;
          console.log(
            'Manufacturing Orders Count:',
            this.manufacturingOrdersCount,
          );
          console.log(res);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => {
        console.error('Error loading manufacturing orders count', err);
      },
    });
  }

  // ===================================================== Manufacturing Orders Count ===============================================================

  loadCustomersCount() {
    this.dashboardService.getCustomersCount().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.customersCount = res.count;
          console.log('Customers Count:', this.customersCount);
          console.log(res);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => {
        console.error('Error loading customers count', err);
      },
    });
  }
  loadClientsGrowth() {
    this.dashboardService.getMonthlyCustomersGrowth().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.clientGrowthData = res.growth;
          this.renderClientGrowthChart();
        }
      },
    });
  }

  // ===================================================== Current Cash Balance ===============================================================
  loadCurrentCashBalance() {
    this.dashboardService.getCurrentCashBalance().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.currentCashBalance = res.result;
          console.log('Current Cash Balance:', this.currentCashBalance);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => {
        console.error('Error loading current cash balance', err);
      },
    });
  }

  loadTopCustomers() {
    this.dashboardService.getTopCustomers().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          console.log('Top Customers Response:', res);
          this.topCustomers = res.result;
          console.log('Top Customers:', this.topCustomers);
        }
      },
      error: (err) => console.error(err),
    });
  }

  loadFinancialAlerts() {
    this.dashboardService.getFinancialAlerts().subscribe({
      next: (res: any) => {
        if (res.isSuccess) {
          this.alerts = res.alerts;
          console.log('Financial Alerts:', this.alerts);
        } else {
          console.log(res.message);
        }
      },
      error: (err: any) => console.error('Error loading financial alerts', err),
    });
  }

  loadNextMonthBalance() {
    this.dashboardService
      .getNextMonthBalance()
      .subscribe((res: { balance: number }) => {
        console.log('Next Month Balance Response:', res);
        this.nextMonthBalance = res.balance;
      });
  }
}
