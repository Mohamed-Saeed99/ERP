import { Component, EventEmitter, Input, Output } from '@angular/core';
import {
  FormBuilder,
  FormControl,
  FormGroup,
  Validators,
} from '@angular/forms';
import { MessageService } from 'primeng/api';
import { TasksService } from './../../../core/services/tasks.service';
import Swal from 'sweetalert2';
import { Title } from '@angular/platform-browser';
import { HrService } from '../../../core/services/hr.service';
import { environment } from '../../../../env/environment';
import { TableFilterComponent } from '../../../shared/table-filter/table-filter.component';

@Component({
  selector: 'app-tasks',
  templateUrl: './tasks.component.html',
  styleUrls: ['./tasks.component.css'],
  providers: [MessageService],
})
export class TasksComponent {
  addTaskForm!: FormGroup;
  selectedFiles: any[] = [];
  tasks!: any[];
  // pagination
  searchTerm!: string;
  totalCount!: number;
  currentPage: number = 1;
  pageSize: number = 16;
  //
  staff: any = [];
  today: string = new Date().toISOString().split('T')[0];
  apiBaseUrl = environment.baseUrlForMedia;
  selectedTask: any = null;
  //filter
  filtertasks: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;

  isRedirectMode = false;
  currentUserLevel: any;

  //result
  taskResult: string = '';
  selectedFile: File | null = null;
  showResultFields = false;
  taskForm!: FormGroup;
  //
  userRole: string | null = null;
  constructor(
    private fb: FormBuilder,
    private messageService: MessageService,
    private tasksService: TasksService,
    private hrService: HrService
  ) { }
  ngOnInit(): void {
    this.loadTasks();
    this.loadStaff();
    this.getCurrentUserJobLevel();
    this.userRole = sessionStorage.getItem('role');
    this.addTaskForm = this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      assigned_to: [[], Validators.required],
      priority: ['', Validators.required],
      due_date: ['', Validators.required],
    });
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });

    this.taskForm = this.fb.group({
      taskResult: ['', Validators.required],
      fileResult: [''],
    });
  }
  loadTasks(): void {
    const filters = this.filterForm?.value || {};
    this.tasksService
      .getAllTasks(this.searchTerm, this.currentPage, this.pageSize)
      .subscribe({
        next: (response: any) => {
          this.tasks = response.result.data;
          console.log('Tasks loaded:', this.tasks);

          this.totalCount = response.result.totalCount;
          this.pageSize = response.result.pageSize;
          this.currentPage = response.result.pageNumber;
          if (!this.filtersInitialized) {
            const statuses = Array.from(
              new Set(
                this.tasks
                  .map((t: { status: any }) => t?.status)
                  .filter(Boolean)
              )
            );
            const priorities = Array.from(
              new Set(
                this.tasks
                  .map((t: { priority: any }) => t?.priority)
                  .filter(Boolean)
              )
            );

            this.filtersConfig = [
              {
                key: 'status',
                type: 'select',
                label: 'الحالة',
                options: statuses.map((s) => ({ name: s, value: s })),
              },
              {
                key: 'priority',
                type: 'select',
                label: 'الأولوية',
                options: priorities.map((p) => ({ name: p, value: p })),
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
          console.error('خطأ في جلب المهام:', err);
          if (err.error) {
            console.error('تفاصيل الخطأ من السيرفر:', err.error);
          }
          if (err.status === 400) {
            console.warn('يبدو أن الطلب غير صحيح (400 Bad Request)');
          }
          this.tasks = [];
        },
      });
  }
  loadStaff() {
    this.hrService.getEmployees(1, 10000, '').subscribe((res: any) => {
      if (res && res.result && res.result.data) {
        this.staff = res.result.data;
        console.log('Staff loaded:', this.staff);
      } else {
        this.staff = [];
      }
    });
  }

  getStatusDotClass(status?: string): string {
    // if (!status) return 'bg-secondary';
    switch (status) {
      case 'تم التنفيذ':
        return 'bg-success';
      case 'قيد التنفيذ':
        return 'bg-warning';
      case 'لم تنفذ':
        return 'bg-danger';
      case 'قيد المراجعة':
        return 'bg-primary';
      case 'ملغي':
        return 'bg-danger';
      default:
        return 'bg-secondary';
    }
  }
  getPriorityDotClass(priority?: string): string {
    // if (!priority) return 'bg-secondary';
    switch (priority) {
      case 'عالية جداً':
        return 'bg-danger';
      case 'عالية':
        return 'bg-danger';
      case 'متوسطة':
        return 'bg-primary';
      case 'منخفضة':
        return 'bg-success';
      case 'منخفضة جداً':
        return 'bg-warning';
      default:
        return 'bg-secondary';
    }
  }
  onFileSelected(event: Event) {
    const target = event.target as HTMLInputElement;
    const files: FileList = target.files as FileList;
    this.selectedFiles = [];

    if (files && files.length > 0) {
      for (let i = 0; i < files.length; i++) {
        const file = files[i];
        const validTypes = ['image/png', 'image/jpeg', 'application/pdf'];
        if (validTypes.includes(file.type)) {
          this.selectedFiles.push(file);
        } else {
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: `الملف ${file.name} غير مدعوم. يُسمح فقط بـ PNG, JPG, JPEG, PDF.`,
          });
        }
      }
    }
  }
  onDragOver(event: DragEvent) {
    event.preventDefault();
  }

  onDrop(event: DragEvent) {
    event.preventDefault();
    if (event.dataTransfer?.files) {
      this.handleFiles(event.dataTransfer.files);
    }
  }
  handleFiles(files: FileList) {
    this.selectedFiles = [];
    Array.from(files).forEach((file: any) => {
      if (file.type.startsWith('image/')) {
        const reader = new FileReader();
        reader.onload = (e: any) => {
          this.selectedFiles.push({
            name: file.name,
            type: file.type,
            preview: e.target.result,
          });
        };
        reader.readAsDataURL(file);
      } else {
        this.selectedFiles.push({
          name: file.name,
          type: file.type,
        });
      }
    });
  }
  removeFile(index: number) {
    this.selectedFiles.splice(index, 1);
  }
  submitTask(): void {
    if (this.addTaskForm.invalid) return;

    const formValue = this.addTaskForm.value;
    const formData = new FormData();

    formData.append('Title', formValue.title);
    formData.append('Description', formValue.description);
    formData.append('Status', 'قيد التنفيذ');
    formData.append('Priority', formValue.priority);

    const startDate = new Date();
    startDate.setHours(0, 0, 0, 0);

    const endDate = new Date(formValue.due_date);
    endDate.setHours(23, 59, 59, 999);

    if (endDate < startDate) {
      Swal.fire({
        icon: 'warning',
        title: 'تاريخ غير صالح',
        text: 'لا يمكن اختيار تاريخ قديم كتاريخ تسليم',
      });
      return;
    }

    formData.append('StartDate', new Date().toISOString().slice(0, 19));
    formData.append('EndDate', endDate.toISOString().slice(0, 19));

    const assigneeIds: number[] =
      this.addTaskForm.get('assigned_to')?.value || [];
    assigneeIds.forEach((id, index) => {
      formData.append(`AssigneeIds[${index}]`, id.toString());
    });

    if (this.selectedFiles && this.selectedFiles.length > 0) {
      this.selectedFiles.forEach((file: File) => {
        formData.append('Files', file, file.name);
      });
    }

    if (this.isRedirectMode) {
      formData.append('IsRedirected', 'true');
    }

    this.tasksService.addTask(formData).subscribe({
      next: (res) => {
        Swal.fire({
          icon: 'success',
          title: this.isRedirectMode
            ? 'تمت إعادة توجيه المهمة بنجاح'
            : 'تمت إضافة المهمة بنجاح',
          confirmButtonColor: '#3085d6',
        });

        this.addTaskForm.reset();
        this.selectedFiles = [];
        this.isRedirectMode = false; // رجّع الوضع العادي
        this.loadTasks();
      },
      error: (err) => {
        console.error('خطأ أثناء الإضافة:', err);
        Swal.fire({
          icon: 'error',
          title: 'حدث خطأ أثناء العملية',
          text: err.message || 'يرجى المحاولة لاحقاً',
        });
      },
    });
  }

  openTaskModal(taskId: number) {
    this.selectedTask = this.tasks.find((t: any) => t.id === taskId);

    if (this.selectedTask?.assigned_to) {
      this.selectedTask.assignedEmployees = this.staff.filter(
        (emp: { id: any }) => this.selectedTask.assigned_to.includes(emp.id)
      );
    }

    const modalElement = document.getElementById('taskDetailsModal');
    if (modalElement) {
      const modal = new (window as any).bootstrap.Modal(modalElement);
      modal.show();
      (window as any).currentTaskModal = modal;
    }
  }

  closeTaskModal() {
    const modalElement = document.getElementById('taskDetailsModal');
    const modal =
      (window as any).currentTaskModal ||
      (window as any).bootstrap.Modal.getInstance(modalElement);
    modal?.hide();
  }

  updateStatus(taskId: number) {
    this.tasksService.updateTaskStatus(taskId).subscribe({
      next: (res) => {
        Swal.fire({
          icon: 'success',
          title: 'تم تحديث الحالة بنجاح',
          showConfirmButton: false,
          timer: 1500,
        }).then(() => {
          this.closeTaskModal();
          this.loadTasks();
        });
      },
      error: (err) => {
        console.error(err);
        Swal.fire({
          icon: 'error',
          title: 'حدث خطأ أثناء تحديث الحالة',
          text: err?.error?.message || 'يرجى المحاولة لاحقاً',
        }).then(() => {
          this.closeTaskModal();
        });
      },
    });
  }
  // pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadTasks();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadTasks();
  }

  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filtertasks = this.tasks.filter((task: any) => {
      let matches = true;

      if (filters['status']) {
        matches = matches && task.status === filters['status'];
      }
      if (filters['priority']) {
        matches = matches && task.priority === filters['priority'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

  deleteTask(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف أو استعادة هذه المهمة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.tasksService.deleteOrRestoreTask(id).subscribe({
          next: () => {
            this.loadTasks();
            this.messageService.add({
              severity: 'success',
              summary: 'تم بنجاح',
              detail: 'تم تنفيذ العملية بنجاح',
            });
          },
          error: (err) => {
            console.error('فشل العملية:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'فشل العملية',
              detail: 'حدث خطأ أثناء التنفيذ',
            });
          },
        });
      }
    });
  }
  //redict task
  redirectTask(task: any) {
    this.isRedirectMode = true;

    this.addTaskForm.patchValue({
      title: task.title,
      due_date: task.endDate ? task.endDate.split('T')[0] : '',
      description: task.description,
      priority: task.priority,
      assigned_to: [],
    });

    this.selectedFiles = [];

    const modalTitle = document.getElementById('addTaskModalLabel');
    if (modalTitle) modalTitle.textContent = 'إعادة توجيه مهمة';
  }

  getCurrentUserJobLevel() {
    this.tasksService.getCurrentUserJobLevel().subscribe({
      next: (res) => {
        if (res?.isSuccess) {
          console.log('Job Level:', res.result);
          this.currentUserLevel = res.result;
        } else {
          console.warn('فشل في جلب المستوى الوظيفي:', res?.message);
        }
      },
      error: (err) => console.error('Error fetching job level:', err),
    });
  }

  //result
  onResultFileSelected(event: any) {
    this.selectedFile = event.target.files[0] || null;
  }
  submitTaskResult(taskId: number) {
    const textResult = this.taskForm.get('taskResult')?.value;

    const formData = new FormData();

    formData.append('TextResults', textResult);

    if (this.selectedFile) {
      formData.append('FileResult', this.selectedFile);
    }

    this.tasksService.addTaskResult(taskId, formData).subscribe({
      next: (res) => {
        console.log('تم ارسال النتيجة بنجاح', res);
        this.taskForm.reset();
        this.selectedFile = null;
        this.loadTasks();
        this.closeResultFields();
        Swal.fire({
          icon: 'success',
          title: 'تمت إضافة نتيجة بنجاح',
          text: res.message,
          confirmButtonColor: '#3085d6',
        });
      },
      error: (err) => {
        console.error('حدث خطأ أثناء ارسال النتيجة', err);
        Swal.fire({
          icon: 'error',
          title: 'حدث خطأ أثناءاضافة نتيجة',
          text: err?.error?.message || 'يرجى المحاولة لاحقاً',
        });
      },
    });
  }

  toggleResultFields() {
    this.showResultFields = !this.showResultFields;
  }
  closeResultFields() {
    this.showResultFields = false;
  }

  getTaskResultFileUrl(task: any): string {
    const fileName = task.fileResultPath.split('/').pop();
    console.log(task.fileResultPath);
    console.log(fileName);
    return `${this.apiBaseUrl}/api/TaskManagement/taskResults/${fileName}`;
  }
}
