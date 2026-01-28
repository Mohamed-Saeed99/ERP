import { Component, EventEmitter, Output, ViewChild, ElementRef } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HrService } from '../../../core/services/hr.service';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
import html2pdf from 'html2pdf.js';
import { Router } from '@angular/router';

@Component({
  selector: 'app-attendance',
  templateUrl: './attendance.component.html',
  styleUrl: './attendance.component.css'
})
export class AttendanceComponent {
  // ================== Employee ==================
  employees: any[] = [];
  selectedEmployee: any;
  addJobForm!: FormGroup;

  // ================== Filters ==================
  filterAttendances: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;


  // ================== Attendance ==================
  attendanceList: any[] = [];
  selectedAttendance: any;
  attendanceForm!: FormGroup;
  @ViewChild('employeeDetailsPDF') employeeDetailsPDF!: ElementRef;
  Math = Math;
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;
  searchTerm: string = '';

  excelPreviewList!: any;
  previewDialogOpen: boolean = false;
  selectedExcelFile!: File;
  //
  userRole: string | null = null;


  constructor(
    private fb: FormBuilder,
    private hrService: HrService,
    private messageService: MessageService,
    private router: Router
  ) {
    this.addJobForm = this.fb.group({
      name: ['', Validators.required],
      status: ['Active', Validators.required],
      jobDepartmentId: ['', Validators.required],
      description: [''],
    });

    this.attendanceForm = this.fb.group({
      employeeId: ['', Validators.required],
      date: ['', Validators.required],
      status: ['Present', Validators.required],
      note: ['']
    });
  }

  ngOnInit() {
    this.loadEmployees();
    this.loadAttendance();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }

  // ================== Employee Methods ==================
  loadEmployees() {
    this.hrService.getEmployees(this.currentPage, this.pageSize, this.searchTerm).subscribe({
      next: (res: any) => {
        this.employees = res.result.data;
      },
      error: (err) => console.error('Error fetching employees', err)
    });
  }

  getEmployeeById(id: number) {
    this.hrService.getEmployeeById(id).subscribe({
      next: (res: any) => this.selectedEmployee = res.result,
      error: (err) => console.error('Error fetching employee', err)
    });
  }

  goToPage(page: number) {
    if (page < 1 || page > this.totalPages()) return;
    this.currentPage = page;
    this.loadAttendance();
  }


  pagesArray(): number[] {
    return Array.from({ length: this.totalPages() }, (_, i) => i + 1);
  }



  totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  search() {
    this.currentPage = 1;
    this.loadAttendance();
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


  // ================== Attendance Methods ==================
  loadAttendance(params: any = {}) {
    const filters = this.filterForm?.value || {};

    const query = {
      pageNumber: this.currentPage,
      pageSize: this.pageSize,
      ...filters,
      ...params
    };

    this.hrService.getAttendance(query).subscribe((res: any) => {

      console.log('Attendance response:', res);

      this.attendanceList = res.result.data || [];
      this.totalCount = res.result.totalCount;

      if (!this.filtersInitialized) {
        const months = Array.from(
          new Set(
            this.attendanceList
              .map((t: { month: any }) => t?.month)
              .filter(Boolean)
          )
        );
        const years = Array.from(
          new Set(
            this.attendanceList
              .map(
                (t: { year: any }) => t?.year
              )
              .filter(Boolean)
          )
        );

        this.filtersConfig = [
          {
            key: 'month',
            type: 'select',
            label: 'الشهر',
            options: months.map((s) => ({ name: s, value: s })),
          },
          {
            key: 'year',
            type: 'select',
            label: 'السنة',
            options: years.map((p) => ({ name: p, value: p })),
          },
        ];

        this.filtersConfig.forEach((f) => {
          if (!this.filterForm.contains(f.key)) {
            this.filterForm.addControl(f.key, this.fb.control(''));
          }
        });

        this.filtersInitialized = true;
      }
    });
  };



  getAttendanceById(id: number) {
    this.hrService.getAttendanceById(id).subscribe({
      next: (res: any) => this.selectedAttendance = res.result,
      error: (err) => console.error('Error fetching attendance', err)
    });
  }

  addAttendance() {
    if (this.attendanceForm.invalid) return;
    this.hrService.addAttendance(this.attendanceForm.value).subscribe({
      next: () => {
        this.loadAttendance();
        this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم إضافة الحضور بنجاح' });
        this.attendanceForm.reset({ status: 'Present' });
      },
      error: (err) => console.error('Error adding attendance', err)
    });
  }

  updateAttendance(id: number, data: any) {
    this.hrService.updateAttendance(id, data).subscribe({
      next: () => {
        this.loadAttendance();
        this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم تعديل الحضور بنجاح' });
      },
      error: (err) => console.error('Error updating attendance', err)
    });
  }


  deleteAttendance(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا الحضور؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result: any) => {
      if (result.isConfirmed) {
        this.hrService.deleteAttendance(id).subscribe({
          next: () => {
            this.attendanceList = this.attendanceList.filter(a => a.id !== id);
            this.filterAttendances = this.filterAttendances.filter(a => a.id !== id);

            if (this.attendanceList.length === 0 && this.currentPage > 1) {
              this.currentPage--;
            }
            this.loadAttendance();

            this.messageService.add({
              severity: 'success',
              summary: 'نجاح',
              detail: 'تم حذف الحضور بنجاح'
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: 'حدث خطأ أثناء حذف الحضور'
            });
          }
        });
      }
    });
  }

  restoreAttendance(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذا الحضور؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result: any) => {
      if (result.isConfirmed) {
        this.hrService.deleteAttendance(id).subscribe({
          next: () => {
            const attendance = this.attendanceList.find(a => a.id === id);
            if (attendance) attendance.isDeleted = false;

            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: 'تم استعادة الحضور بنجاح'
            });
          },
          error: (err: any) => {
            console.error('فشل الاستعادة:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: 'حدث خطأ أثناء عملية الاستعادة'
            });
          }
        });
      }
    });
  }



  approveAttendance(data: any) {
    this.hrService.approveAttendance(data).subscribe({
      next: () => {
        this.loadAttendance();
        this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم اعتماد الحضور بنجاح' });
      },
      error: (err) => console.error('Error approving attendance', err)
    });
  }

  importCsv(file: File) {
    this.hrService.importCsv(file).subscribe({
      next: () => this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم استيراد CSV بنجاح' }),
      error: (err) => console.error('Error importing CSV', err)
    });
  }

  importExcel(file: File) {
    this.hrService.importExcel(file).subscribe({
      next: () => this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم استيراد Excel بنجاح' }),
      error: (err) => console.error('Error importing Excel', err)
    });
  }

  onExcelUpload(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.hrService.importExcel(file).subscribe({
        next: (res) => {
          this.messageService.add({
            severity: 'success',
            summary: 'نجاح',
            detail: 'تم رفع ملف Excel بنجاح'
          });
          this.loadAttendance();
        },
        error: (err) => {
          console.error('Error uploading Excel', err);
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: 'حدث خطأ أثناء رفع ملف Excel'
          });
        }
      });
    }
  }

  onCsvUpload(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.hrService.importCsv(file).subscribe({
        next: (res) => {
          this.messageService.add({
            severity: 'success',
            summary: 'نجاح',
            detail: 'تم رفع ملف CSV بنجاح'
          });
          this.loadAttendance();
        },
        error: (err) => {
          console.error('Error uploading CSV', err);
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: 'حدث خطأ أثناء رفع ملف CSV'
          });
        }
      });
    }
  }

  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

  trackByAttendanceId(index: number, item: any): number {
    return item.id;
  }

  openAttendanceModal(id: number): void {
    this.getAttendanceById(id);
  }

  exportAttendanceToPDF(): void {
    const element = document.getElementById('attendanceDetailsModal');
    if (!element) return;

    const opt = {
      margin: 0.5,
      filename: `تفاصيل_الحضور_${this.selectedAttendance?.employeeName || 'بدون_اسم'}.pdf`,
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2 },
      jsPDF: { unit: 'in', format: 'a4', orientation: 'portrait' as const }
    };

    import('html2pdf.js').then((html2pdf: any) => {
      html2pdf.default().from(element).set(opt).save();
    });
  }


  onExcelPreviewUpload(event: any) {
    const file = event.target.files[0];
    if (!file) return;
    this.selectedExcelFile = file;

    this.hrService.previewExcel(file).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.excelPreviewList = res.result || [];
          this.previewDialogOpen = true;
        } else {
          console.log(res)
          const message = `${res.message} يرجى التأكد من ان الاسماء في جدول الموظفين`;

          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: message
          });
        }
      },
      error: (err) => {
        console.error('Error previewing Excel', err);
        const message = err.error?.userMessage || err.error?.message || 'حدثثث خطأ أثناء عرض المعاينة';
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: message });
      }
    });
  }


  saveExcelPreview() {
    if (!this.excelPreviewList || this.excelPreviewList.length === 0) return;

    this.hrService.saveImportedAttendances(this.excelPreviewList).subscribe({
      next: (res) => {
        if (res.isSuccess) {
          this.messageService.add({ severity: 'success', summary: 'نجاح', detail: res.result });
          this.previewDialogOpen = false;
          this.excelPreviewList = [];
          this.loadAttendance();
        } else {
          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: res.message });
        }
      },
      error: (err) => {
        console.error('Error saving Excel preview', err);
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء حفظ البيانات' });
      }
    });
  }

  applyLocalFilters(filters: { [key: string]: any }) {
    if (!this.attendanceList) return;

    this.filterAttendances = this.attendanceList.filter((attendance: any) => {
      let matches = true;

      if (filters['month']) {
        matches = matches && attendance.month == filters['month'];
      }
      if (filters['year']) {
        matches = matches && attendance.year == filters['year'];
      }

      return matches;
    });
  }




}
