import { Component, ElementRef, EventEmitter, Output, ViewChild } from '@angular/core';
import { Employee } from '../../../core/models/hr/employee';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { HrService } from '../../../core/services/hr.service';
import { Router } from '@angular/router';
import html2pdf from 'html2pdf.js';

@Component({
  selector: 'app-employees',
  templateUrl: './employees.component.html',
  styleUrl: './employees.component.css',
  providers: [MessageService]
})
export class EmployeesComponent {
  @ViewChild('employeeDetailsPDF', { static: false }) employeeDetailsPDF!: ElementRef;
  userName: string = '';
  form: any;
  get today(): string {
    const date = new Date();
    const dateStr = date.toLocaleDateString('ar-EG', {
      weekday: 'long',
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
    const timeStr = date.toLocaleTimeString('ar-EG', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true
    });
    return `${dateStr} - الساعة ${timeStr}`;
  }
  //
  isEditMode: boolean = false;
  currentJobId: number | null = null;
  isFilter: boolean = false;
  //
  employees: Employee[] = [];
  selectedEmployee!: any;
  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';
  //
  addJobForm!: FormGroup;
  //filter
  filteremployee: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;

  constructor(private fb: FormBuilder, private hrService: HrService, private messageService: MessageService, private router: Router) {
    this.addJobForm = this.fb.group({
      name: ['', Validators.required],
      status: ['Active', Validators.required],
      jobDepartmentId: ['', Validators.required],
      description: [''],
    });
  }
  ngOnInit() {
    this.loadEmployees();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });

  }
  // CRUD
  loadEmployees() {
    this.hrService.getEmployees(this.currentPage, this.pageSize, this.searchTerm).subscribe({
      next: (res: any) => {
        this.employees = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log('employees', this.employees);
        console.log(res);
        if (!this.filtersInitialized) {
          const jobTitleNames = Array.from(new Set(this.employees.map((t: { jobTitleName: any; }) => t?.jobTitleName).filter(Boolean)));
          const jobDepartmentNames = Array.from(new Set(this.employees.map((t: { jobDepartmentName: any; }) => t?.jobDepartmentName).filter(Boolean)));

          this.filtersConfig = [
            { key: 'jobTitleName', type: 'select', label: '	الوظيفة', options: jobTitleNames.map(s => ({ name: s, value: s })) },
            { key: 'jobDepartmentName', type: 'select', label: 'القسم', options: jobDepartmentNames.map(p => ({ name: p, value: p })) },
          ];

          this.filtersConfig.forEach(f => {
            if (!this.filterForm.contains(f.key)) {
              this.filterForm.addControl(f.key, this.fb.control(''));
            }
          });

          this.filtersInitialized = true;
        }
      },
      error: (err) => {
        console.error('Error fetching entries', err);
      }
    });
  }
  trackByEmployee(index: number, item: any) {
    return item.id;
  }
  openStaffModal(id: number) {
    this.getEmployeeById(id);
  }
  getEmployeeById(id: number) {
    this.hrService.getEmployeeById(id).subscribe({
      next: (res: any) => {
        this.selectedEmployee = res.result;
        console.log('selectedEmployee', this.selectedEmployee);
      },
      error: (err) => {
        console.error('Error fetching entries', err);
      }
    });
  }
  addEmployee() {

  }
  deleteEmployee(id: number) {

  }
  //
  get math() {
    return Math;
  }
  goToPage(page: number) {
    this.currentPage = page;
    this.loadEmployees();
  }
  search() {
    this.loadEmployees();
  }
  resetFormOnClose() {
    this.addJobForm.reset();
    this.isEditMode = false;
    this.currentJobId = null;
  }
  getStatusName(type: string): string {
    const map: { [key: string]: string } = {
      Active: 'نشط',
      Inactive: 'غير نشط',
      Suspended: 'مفصول',
      OnLeave: 'مستقيل'
    };
    return map[type] || type;
  }
  getStatusDotClass(status: string): string {
    switch (status) {
      case 'Active': return 'bg-success';
      case 'Inactive': return 'bg-danger';
      default: return 'bg-secondary';
    }
  }
  getArabicGender(gender: string) {
    if (gender === 'Male') {
      return 'ذكر';
    } else if (gender === 'Female') {
      return 'أنثى';
    }
    return '';
  }
  getArabicMaritalStatus(maritalStatus: string) {
    if (maritalStatus === 'Single') {
      return 'أعزب';
    } else if (maritalStatus === 'Married') {
      return 'متزوج';
    } else if (maritalStatus === 'Divorced') {
      return 'مطلق';
    } else if (maritalStatus === 'Widowed') {
      return 'أرمل';
    }
    return '';
  }
  getArabicStatus(status: string) {
    if (status === 'Active') {
      return 'نشط';
    } else if (status === 'Inactive') {
      return 'غير نشط';
    }
    return '';
  }
  //
  editEmployee(employeeId: number) {
    this.router.navigate(['/hr/add-employee'], { queryParams: { id: employeeId } });
    const backdrop = document.querySelector('.modal-backdrop');
    if (backdrop) backdrop.remove();
  }
  exportToPDF() {
    const element = this.employeeDetailsPDF.nativeElement;

    const options = {
      margin: 0.5,
      filename: `تفاصيل_الموظف_${this.selectedEmployee?.fullName || 'بدون_اسم'}.pdf`,
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'landscape' as const }
    };

    html2pdf().from(element).set(options).save();
  }

  suspendEmployee() {
    this.hrService.updateInActiveEmployeeStatus(this.selectedEmployee.id, 'Inactive').subscribe({
      next: () => {
        this.loadEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم تعليق الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تعليق الموظف'
        });
      }
    });
  }
  activeEmployee() {
    this.hrService.updateActiveEmployeeStatus(this.selectedEmployee.id, 'Active').subscribe({
      next: () => {
        this.loadEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم تنشيط الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء تنشيط الموظف'
        });
      }
    });
  }
  onLeaveEmployee() {
    this.hrService.updateOnLeaveEmployeeStatus(this.selectedEmployee.id, 'OnLeave').subscribe({
      next: () => {
        this.loadEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم إقالة الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء إقالة الموظف'
        });
      }
    });
  }

  suspendedEmployee() {
    this.hrService.updateSuspendedEmployeeStatus(this.selectedEmployee.id, 'Suspended').subscribe({
      next: () => {
        this.loadEmployees();
        this.messageService.add({
          severity: 'success',
          summary: 'نجاح',
          detail: 'تم فصل الموظف بنجاح'
        });
      },
      error: (err) => {
        console.error('Error updating employee status', err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'حدث خطأ أثناء فصل الموظف'
        });
      }
    });
  }





  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filteremployee = this.employees.filter((employee: any) => {
      let matches = true;

      if (filters['jobTitleName']) {
        matches = matches && employee.jobTitleName === filters['jobTitleName'];
      }
      if (filters['jobDepartmentName']) {
        matches = matches && employee.jobDepartmentName === filters['jobDepartmentName'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}

