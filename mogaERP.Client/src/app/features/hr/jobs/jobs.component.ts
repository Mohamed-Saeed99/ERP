import { Component, EventEmitter, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { HrService } from '../../../core/services/hr.service';
import { JobTitle } from '../../../core/models/hr/jobTitle';
import { Department } from '../../../core/models/system-settings/departments';
import Swal from 'sweetalert2';
declare var bootstrap: any;
@Component({
  selector: 'app-jobs',
  templateUrl: './jobs.component.html',
  styleUrl: './jobs.component.css',
  providers: [MessageService],
})
export class JobsComponent {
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
  currentJobId: number | null = null;
  isFilter: boolean = false;
  //
  jobs!: any;
  jobDepartments!: Department[];
  // pagination state
  // pageSize: number = 2;
  // totalCount: number = 100;
  // currentPage: number = 1;
  searchTerm: string = '';
  //
  addJobForm!: FormGroup;
  //filter
  filterjobs: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;
  constructor(private fb: FormBuilder, private hrService: HrService, private messageService: MessageService) {
    this.addJobForm = this.fb.group({
      name: ['', Validators.required],
      status: ['Active', Validators.required],
      jobDepartmentId: ['', Validators.required],
      description: [''],
    });
  }
  ngOnInit() {
    this.loadJobs();
    this.loadJobDepartments();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });
  }
  // CRUD
  loadJobs() {
    this.hrService.getTitles(this.searchTerm).subscribe({
      next: (res: any) => {
        this.jobs = res.result;
        console.log('jobs', this.jobs);
        console.log(res);
        if (!this.filtersInitialized) {
          const statuses = Array.from(new Set(this.jobs.map((t: { status: any; }) => t?.status).filter(Boolean)));
          const jobDepartmentNames = Array.from(new Set(this.jobs.map((t: { jobDepartmentName: any; }) => t?.jobDepartmentName).filter(Boolean)));

          this.filtersConfig = [
            {
              key: 'jobDepartmentName',
              type: 'select',
              label: 'القسم',
              options: jobDepartmentNames.map((p) => ({ name: p, value: p })),
            },
            {
              key: 'status',
              type: 'select',
              label: 'الحالة',
              options: statuses.map((p) => ({
                name: p === 'Active' ? 'نشط' : p === 'Inactive' ? 'غير نشط' : p,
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
  loadJobDepartments() {
    this.hrService.getDepartments().subscribe({
      next: (res: any) => {
        this.jobDepartments = res.result.filter((d: any) => !d.isDeleted);

        console.log('jobDepartments', this.jobDepartments);
      },
      error: (err) => {
        console.error('Error fetching entries', err);
      },
    });
  }


  trackByJob(index: number, item: any) {
    return item.id;
  }
  addJobTitle() {
    if (this.addJobForm.invalid) {
      this.addJobForm.markAllAsTouched();
      return;
    }

    const formData = this.addJobForm.value;
    this.addJobForm.markAsUntouched();

    if (this.isEditMode && this.currentJobId !== null) {
      this.hrService.updateTitle(this.currentJobId, formData).subscribe({
        next: (data: any) => {
          console.log(data);
          this.loadJobs();
          // this.addJobForm.reset();
          this.addJobForm.get('name')?.setValue('');
          this.addJobForm.get('jobDepartmentId')?.setValue('');
          this.addJobForm.get('description')?.setValue('');
          this.isEditMode = false;
          this.currentJobId = null;
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل الوظيفة بنجاح',
          });
          this.addJobForm.reset();
          this.addJobForm.markAsPristine();
          this.addJobForm.markAsUntouched();
          this.isEditMode = false;
          this.currentJobId = null;
          setTimeout(() => {
            const modalElement = document.getElementById('addjobTitleModal');
            if (modalElement) {
              const modalInstance = bootstrap.Modal.getInstance(modalElement);
              modalInstance?.hide();
            }
            this.resetFormOnClose();
          }, 1000);
        },
        error: (err) => {
          console.error('فشل التعديل:', err);
        },
      });
    } else {
      this.hrService.addTitle(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          this.loadJobs();
          // this.addJobForm.reset();
          this.addJobForm.get('name')?.setValue('');
          this.addJobForm.get('jobDepartmentId')?.setValue('');
          this.addJobForm.get('description')?.setValue('');
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة الوظيفة بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة الوظيفة',
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  title!: any;
  editJobTitle(id: number) {
    this.isEditMode = true;
    this.currentJobId = id;

    this.hrService.getTitleById(id).subscribe({
      next: (data: any) => {
        this.title = data.result;
        console.log('title:', this.title);
        // this.addJobForm.reset();
        this.addJobForm.get('name')?.setValue('');
        this.addJobForm.get('jobDepartmentId')?.setValue('');
        this.addJobForm.get('description')?.setValue('');
        let statusValue = this.title.status === 'Active' ? 'Active' : 'Inactive';
        this.addJobForm.patchValue({
          name: this.title.name,
          jobDepartmentId: this.title.jobDepartmentId,
          status: statusValue,
          description: this.title.description,
        });
        console.log('Form value after patch:', this.addJobForm.value);
        console.log('typeof statusValue:', typeof statusValue);
        console.log('statusValue set to:', statusValue);
        const modal = new bootstrap.Modal(
          document.getElementById('addjobTitleModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات القسم:', err);
      },
    });
  }

  deleteJobTitle(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا المسمى الوظيفي؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteTitle(id).subscribe({
          next: (res: any) => {
            const title = this.jobs.find((d: any) => d.id === id);
            if (title) title.isDeleted = true;

            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: res?.message || 'تم حذف المسمى الوظيفي بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: err?.userMessage || 'حدث خطأ أثناء عملية الحذف',
            });
          },
        });
      }
    });
  }

  restoreJobTitle(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذا المسمى الوظيفي؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteTitle(id).subscribe({
          next: (res: any) => {
            const title = this.jobs.find((d: any) => d.id === id);
            if (title) title.isDeleted = false;

            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: res?.message || 'تم استعادة المسمى الوظيفي بنجاح',
            });
          },
          error: (err: any) => {
            console.error('فشل الاستعادة:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: 'حدث خطأ أثناء عملية الاستعادة',
            });
          },
        });
      }
    });
  }

  //
  search() {
    this.loadJobs();
  }
  resetFormOnClose() {
    this.addJobForm.reset({
      name: '',
      status: 'Active',
      description: '',
      jobDepartmentId: ''

    });
    this.addJobForm.markAsPristine();
    this.addJobForm.markAsUntouched();
    this.isEditMode = false;
    this.currentJobId = null;
  }
  getStatusName(type: string): string {
    const map: { [key: string]: string } = {
      Active: 'نشط',
      Inactive: 'غير نشط',
    };
    return map[type] || type;
  }
  getStatusDotClass(status: string): string {
    switch (status) {
      case 'Active':
        return 'bg-success';
      case 'Inactive':
        return 'bg-danger';
      default:
        return 'bg-secondary';
    }
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterjobs = this.jobs.filter((job: any) => {
      let matches = true;
      if (filters['jobDepartmentName']) {
        matches = matches && job.jobDepartmentName === filters['jobDepartmentName'];
      }
      if (filters['status']) {
        matches = matches && job.status === filters['status'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }


}
