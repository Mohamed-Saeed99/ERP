import { Component, EventEmitter, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { HrService } from '../../../core/services/hr.service';
import Swal from 'sweetalert2';
declare var bootstrap: any;

@Component({
  selector: 'app-job-levels',
  templateUrl: './job-levels.component.html',
  styleUrl: './job-levels.component.css',
  providers: [MessageService],
})
export class JobLevelsComponent {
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
  currentLevelId: number | null = null;
  isFilter: boolean = false;
  //
  levels!: any;

  // pagination state
  // pageSize: number = 2;
  // totalCount: number = 100;
  // currentPage: number = 1;
  searchTerm: string = '';
  //
  addLevelForm!: FormGroup;
  //filter
  filterlevels: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;
  constructor(private fb: FormBuilder, private hrService: HrService, private messageService: MessageService) {
    this.addLevelForm = this.fb.group({
      name: ['', Validators.required],
      status: ['Active', Validators.required],
      description: [''],
    });
  }
  ngOnInit() {
    this.loadJobLevels();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });
  }
  // CRUD
  loadJobLevels() {
    this.hrService.getLevels(this.searchTerm).subscribe({
      next: (res: any) => {
        this.levels = res.result;
        console.log('levels', this.levels);
        console.log(res);
        if (!this.filtersInitialized) {
          const names = Array.from(new Set(this.levels.map((t: { name: any; }) => t?.name).filter(Boolean)));
          const statuses = Array.from(new Set(this.levels.map((t: { status: any; }) => t?.status).filter(Boolean)));

          this.filtersConfig = [
            { key: 'name', type: 'select', label: 'الاسم', options: names.map(s => ({ name: s, value: s })) },
            {
              key: 'status',
              type: 'select',
              label: 'الحالة',
              options: statuses.map(p => ({
                name: p === 'Active' ? 'نشط' : p === 'Inactive' ? 'غير نشط' : p,
                value: p
              }))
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
  trackByLevel(index: number, item: any) {
    return item.id;
  }
  addJobLevel() {
    if (this.addLevelForm.invalid) {
      this.addLevelForm.markAllAsTouched();
      return;
    }

    const formData = this.addLevelForm.value;
    this.addLevelForm.markAsUntouched();

    if (this.isEditMode && this.currentLevelId !== null) {
      this.hrService.updateLevel(this.currentLevelId, formData).subscribe({
        next: (data: any) => {
          console.log(data);
          this.loadJobLevels();
          // this.addLevelForm.reset();
          this.isEditMode = false;
          this.currentLevelId = null;
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل المستوى الوظيفي بنجاح',
          });
          this.addLevelForm.reset();
          this.addLevelForm.markAsPristine();
          this.addLevelForm.markAsUntouched();
          this.isEditMode = false;
          this.currentLevelId = null;
          setTimeout(() => {
            const modalElement = document.getElementById('addjobLevelModal');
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
      this.hrService.addLevel(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          this.loadJobLevels();
          // this.addLevelForm.reset();
          this.addLevelForm.get('name')?.setValue('');
          this.addLevelForm.get('description')?.setValue('');
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة المستوى الوظيفي بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة المستوى الوظيفي',
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        },
      });
    }
  }
  level!: any;
  editJobLevel(id: number) {
    this.isEditMode = true;
    this.currentLevelId = id;
    this.hrService.getLevelById(id).subscribe({
      next: (data: any) => {
        // this.jobLevelForm.reset();
        this.addLevelForm.get('name')?.setValue('');
        this.addLevelForm.get('description')?.setValue('');
        this.level = data.result;
        let statusValue = this.level.status === 'Active' ? 'Active' : 'Inactive';
        this.addLevelForm.patchValue({
          name: this.level.name,
          status: statusValue,
          description: this.level.description,
        });
        console.log('Form value after patch:', this.addLevelForm.value);
        console.log('typeof statusValue:', typeof statusValue);
        console.log('statusValue set to:', statusValue);
        const modal = new bootstrap.Modal(
          document.getElementById('addjobLevelModal')!
        );
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المستوى الوظيفي:', err);
      },
    });
  }
  deleteJobLevel(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا القسم؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteLevel(id).subscribe({
          next: (res: any) => {
            const level = this.levels.find((d: any) => d.id === id);
            if (level) level.isDeleted = true;

            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: res?.message || 'تم حذف المستوى بنجاح',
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

  restoreJobLevel(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذا المستوى؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteLevel(id).subscribe({
          next: (res: any) => {
            // تحديث الـ array محلياً
            const level = this.levels.find((d: any) => d.id === id);
            if (level) level.isDeleted = false;

            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: res?.message || 'تم استعادة المستوى بنجاح',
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
    this.loadJobLevels();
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
  resetFormOnClose() {
    this.addLevelForm.reset({
      name: '',
      status: 'Active',
      description: ''
    });
    this.addLevelForm.markAsPristine();
    this.addLevelForm.markAsUntouched();
    this.isEditMode = false;
    this.currentLevelId = null;
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterlevels = this.levels.filter((level: any) => {
      let matches = true;

      if (filters['name']) {
        matches = matches && level.name === filters['name'];
      }
      if (filters['status']) {
        matches = matches && level.status === filters['status'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

}
