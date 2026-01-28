import { Component, EventEmitter, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { HrService } from '../../../core/services/hr.service';
import Swal from 'sweetalert2';
declare var bootstrap: any
@Component({
  selector: 'app-job-categories',
  templateUrl: './job-categories.component.html',
  styleUrl: './job-categories.component.css',
  providers: [MessageService]
})
export class JobCategoriesComponent {
  userName: string = '';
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
  currentCategoryId: number | null = null;
  isFilter: boolean = false;
  //
  categories!: any;

  // pagination state
  // pageSize: number = 2;
  // totalCount: number = 100;
  // currentPage: number = 1;
  searchTerm: string = '';
  //
  addCategoryForm!: FormGroup;
  //filter
  filtercategories: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;

  constructor(private fb: FormBuilder, private hrService: HrService, private messageService: MessageService) {
    this.addCategoryForm = this.fb.group({
      name: ['', Validators.required],
      status: ['Active', Validators.required],
      description: [''],
    });
  }
  ngOnInit() {
    this.loadJobCategories();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });

  }
  //
  loadJobCategories() {
    this.hrService.getTypes(this.searchTerm).subscribe({
      next: (res: any) => {
        this.categories = res.result;
        console.log('Categories', this.categories);
        console.log(res);
        if (!this.filtersInitialized) {
          const names = Array.from(new Set(this.categories.map((t: { name: any; }) => t?.name).filter(Boolean)));
          const statuses = Array.from(new Set(this.categories.map((t: { status: any; }) => t?.status).filter(Boolean)));

          this.filtersConfig = [
            { key: 'name', type: 'select', label: 'الاسم', options: names.map(s => ({ name: s, value: s })) },
            { key: 'status', type: 'select', label: 'الحالة', options: statuses.map(p => ({ name: p, value: p })) },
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
  trackByCategory(index: number, item: any) {
    return item.id;
  }
  addJobCategory() {
    if (this.addCategoryForm.invalid) {
      this.addCategoryForm.markAllAsTouched();
      return;
    }

    const formData = this.addCategoryForm.value;
    this.addCategoryForm.markAsUntouched();
    if (this.isEditMode && this.currentCategoryId !== null) {
      this.hrService.updateType(this.currentCategoryId, formData).subscribe({
        next: (data: any) => {
          console.log(data);
          this.loadJobCategories();
          // this.addCategoryForm.reset();
          this.addCategoryForm.get('name')?.setValue('');
          this.addCategoryForm.get('description')?.setValue('');
          this.isEditMode = false;
          this.currentCategoryId = null;
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل النوع الوظيفي بنجاح',
          });
          this.addCategoryForm.reset();
          this.addCategoryForm.markAsPristine();
          this.addCategoryForm.markAsUntouched();
          this.isEditMode = false;
          this.currentCategoryId = null;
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
        }
      });
    } else {
      this.hrService.addType(formData).subscribe({
        next: (res: any) => {
          console.log(res);
          this.loadJobCategories();
          // this.addCategoryForm.reset();
          this.addCategoryForm.get('name')?.setValue('');
          this.addCategoryForm.get('description')?.setValue('');
          if (res.isSuccess == true) {
            this.messageService.add({
              severity: 'success',
              summary: 'تم الإضافة بنجاح',
              detail: 'تم إضافة النوع الوظيفي بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة النوع الوظيفي',
            });
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
        }
      });
    }
  }
  category!: any;
  editJobCategory(id: number) {
    this.isEditMode = true;
    this.currentCategoryId = id;
    this.hrService.getTypeById(id).subscribe({
      next: (data: any) => {
        // this.jobLevelForm.reset();
        this.addCategoryForm.get('name')?.setValue('');
        this.addCategoryForm.get('description')?.setValue('');
        this.category = data.result;
        let statusValue = this.category.status === 'Active' ? 'Active' : 'Inactive';
        this.addCategoryForm.patchValue({
          name: this.category.name,
          status: statusValue,
          description: this.category.description,
        });
        console.log('Form value after patch:', this.addCategoryForm.value);
        console.log('typeof statusValue:', typeof statusValue);
        console.log('statusValue set to:', statusValue);
        const modal = new bootstrap.Modal(document.getElementById('addjobCategoryModal')!);
        modal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات النوع الوظيفي:', err);
      }
    });
  }

  deleteJobCategory(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف فئة الوظيفة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteType(id).subscribe({
          next: (res: any) => {
            const type = this.categories.find((d: any) => d.id === id);
            if (type) type.isDeleted = true;

            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: res?.message || 'تم حذف فئة الوظيفة بنجاح',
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

  restoreJobCategory(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة فئة الوظيفة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteType(id).subscribe({
          next: (res: any) => {
            const type = this.categories.find((d: any) => d.id === id);
            if (type) type.isDeleted = false;

            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: res?.message || 'تم استعادة فئة الوظيفة بنجاح',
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
    this.loadJobCategories();
  }
  getStatusDotClass(status: string): string {
    return status === 'Active' ? 'bg-success' : 'bg-danger';
  }
  getStatusName(status: string): string {
    return status === 'Active' ? 'نشط' : 'غير نشط';
  }
  resetFormOnClose() {
    this.addCategoryForm.reset({
      name: '',
      status: 'Active',
      description: ''
    });
    this.addCategoryForm.markAsPristine();
    this.addCategoryForm.markAsUntouched();
    this.isEditMode = false;
    this.currentCategoryId = null;
  }

  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filtercategories = this.categories.filter((category: any) => {
      let matches = true;

      if (filters['name']) {
        matches = matches && category.name === filters['name'];
      }
      if (filters['status']) {
        matches = matches && category.status === filters['status'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
