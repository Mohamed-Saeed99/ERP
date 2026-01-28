import { HrService } from './../../../core/services/hr.service';
import { Component, OnInit } from '@angular/core';
import { project } from '../../../core/models/projects/project';
import { Customers } from '../../../core/models/system-settings/customers';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ProjectsService } from '../../../core/services/projects.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';
import { MessageService } from 'primeng/api';
import Swal from 'sweetalert2';
import { Employee } from '../../../core/models/hr/employee';
import { environment } from '../../../../env/environment';
declare var bootstrap: any;
@Component({
  selector: 'app-project-management',
  templateUrl: './project-management.component.html',
  styleUrl: './project-management.component.css',
  providers: [MessageService],
})
export class ProjectsManagementComponent implements OnInit {
  projects!: project[];
  selectedProject!: any;
  customers!: Customers[];
  staffMembers!: Employee[];

  userName: string = sessionStorage.getItem('userName') || '';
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

  isEditMode: boolean = false;
  currentProjectId: number | null = null;
  projectData!: project;
  isFilter: boolean = false;
  // pagination state
  pageSize: number = 16;
  totalCount: number = 0;
  currentPage: number = 1;
  searchTerm: string = '';
  pageNumber: number = 1;
  // Form Group
  addProjectForm!: FormGroup;
  //
  userRole: string | null = null;
  // Constructor
  constructor(
    private projectService: ProjectsService,
    private sysSettingsService: SysSettingsService,
    private fb: FormBuilder,
    private messageService: MessageService,
    private HrService: HrService
  ) {
    this.addProjectForm = this.fb.group({
      name: ['', Validators.required],
      startDate: [this.formatDate(new Date()), Validators.required],
      endDate: ['', Validators.required],
      budget: [0, Validators.required],
      customerId: [null],
      description: [''],
      type: [null, Validators.required],
      status: [null, Validators.required],
      image: [null],
      attachments: [[]],
      teamMemberIds: [[]],
    });
  }

  projectTypes = [
    { type: 'Software', label: 'سوفتوير' },
    { type: 'Hardware', label: 'هاردوير' },
    { type: 'DigitalMarketing', label: 'تسويق إلكتروني' },
  ];

  projectStatuses = [
    { status: 'NotStarted', label: 'لم يبدأ بعد' },
    { status: 'InProgress', label: 'قيد التنفيذ' },
    { status: 'Completed', label: 'مكتمل' },
    { status: 'OnHold', label: 'متوقف مؤقتًا' },
    { status: 'Cancelled', label: 'ملغي' },
  ];
  private formatDate(date: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');
    const yyyy = date.getFullYear();
    const MM = pad(date.getMonth() + 1);
    const dd = pad(date.getDate());
    return `${yyyy}-${MM}-${dd}`;
  }

  // OnInit
  ngOnInit(): void {
    this.loadProjects();
    this.loadCustomers();
    this.loadStaffMembers();
    this.userRole = sessionStorage.getItem('role');
  }

  // View Project Details
  showDetailsModal = false;
  baseUrl = `${environment.baseUrlForMedia}`;
  viewProject(projectId: number) {
    this.projectService.getProjectById(projectId).subscribe({
      next: (response: any) => {
        if (response && response.result) {
          this.selectedProject = response.result;
          console.log('selectedProject', this.selectedProject);

          if (this.selectedProject.imageUrl) {
            this.selectedProject.imageUrl =
              this.baseUrl + this.selectedProject.imageUrl;
          }

          if (this.selectedProject.attachments?.length > 0) {
            this.selectedProject.attachments =
              this.selectedProject.attachments.map((a: any) => ({
                ...a,
                fileUrl: this.baseUrl + a.fileUrl,
              }));
          }

          const modalElement = document.getElementById('projectDetailsModal');
          const modal = new bootstrap.Modal(modalElement!);
          modal.show();
        } else {
          console.error('Project data not found in response');
        }
      },
      error: (err) => {
        console.error('فشل تحميل تفاصيل المشروع', err);
      },
    });
  }
  // Load Projects
  loadProjects() {
    this.projectService
      .getAllProjects(this.currentPage, this.pageSize, this.searchTerm)
      .subscribe({
        next: (res: any) => {
          this.projects = res.result.data;
          this.totalCount = res.result.totalCount;
          this.pageSize = res.result.pageSize;
          this.currentPage = res.result.pageNumber;
        },
        error: (err) => {
          console.error('Error loading projects', err);
        },
      });
  }

  // Load Customers
  loadCustomers() {
    this.sysSettingsService.getCustomers(1, 10000, '').subscribe({
      next: (res: any) => {
        this.customers = res.result.data;
        console.log('Customers :  ', this.customers);
      },
      error: () => {
        console.error('Error loading customers');
      },
    });
  }

  // load staff members
  loadStaffMembers() {
    this.HrService.getEmployees(1, 10000, '').subscribe({
      next: (res: any) => {
        this.staffMembers = res.result.data;
        console.log('Staff Members :  ', this.staffMembers);
      },
      error: () => {
        console.error('Error loading staff members');
      },
    });
  }
  // Track By Function
  trackByProject(index: number, project: any) {
    return project.id;
  }

  // Search Function
  search() {
    this.currentPage = 1;
    this.loadProjects();
  }

  selectedImageName: string | null = null;
  selectedAttachmentsNames: string[] = [];

  onImageSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.addProjectForm.patchValue({ image: file });
      this.selectedImageName = file.name;
    }
  }

  onAttachmentsSelected(event: any) {
    const files = event.target.files;
    if (files && files.length > 0) {
      const fileList: File[] = Array.from(files);
      this.addProjectForm.patchValue({ attachments: fileList });
      this.selectedAttachmentsNames = fileList.map((f) => f.name);
    }
  }

  clearFileInputs() {
    this.selectedImageName = null;
    this.selectedAttachmentsNames = [];
    this.addProjectForm.patchValue({
      image: null,
      attachments: [],
    });

    const imageInput = document.getElementById('image') as HTMLInputElement;
    const attachmentsInput = document.getElementById(
      'attachments'
    ) as HTMLInputElement;
    if (imageInput) imageInput.value = '';
    if (attachmentsInput) attachmentsInput.value = '';
  }

  addProject() {
    if (this.addProjectForm.invalid) {
      this.addProjectForm.markAllAsTouched();
      return;
    }
    const formValues = this.addProjectForm.value;
    const formData = new FormData();

    formData.append('Name', formValues.name);
    formData.append('Description', formValues.description || '');
    formData.append('StartDate', formValues.startDate);
    formData.append('EndDate', formValues.endDate);
    formData.append('Budget', formValues.budget);
    formData.append('CustomerId', formValues.customerId?.toString() || '');
    formData.append('Type', formValues.type);
    formData.append('Status', formValues.status);

    if (formValues.image instanceof File) {
      formData.append('Image', formValues.image, formValues.image.name);
    }

    if (formValues.attachments && formValues.attachments.length > 0) {
      formValues.attachments.forEach((file: File, index: number) => {
        formData.append('Attachments', file, file.name);
      });
    }

    if (formValues.teamMemberIds && formValues.teamMemberIds.length > 0) {
      formValues.teamMemberIds.forEach((id: number) => {
        formData.append('TeamMemberIds', id.toString());
      });
    }

    console.log('Data before sending:', formData);

    if (this.isEditMode === false || this.currentProjectId === null) {
      this.projectService.addProject(formData).subscribe({
        next: (data: any) => {
          this.messageService.add({
            severity: 'success',
            summary: 'تمت الإضافة بنجاح',
            detail: 'تمت إضافة المشروع بنجاح',
          });
          this.loadProjects();
          this.addProjectForm.reset();
          this.clearFileInputs();

          const modal = bootstrap.Modal.getInstance(
            document.getElementById('addProjectModal')!
          );
          modal?.hide();
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'خطأ',
            detail: 'حدث خطأ أثناء إضافة المشروع',
          });
        },
      });
    } else {
      this.projectService
        .editProject(this.currentProjectId!, formData)
        .subscribe({
          next: () => {
            this.loadProjects();
            this.addProjectForm.reset();
            this.clearFileInputs();
            this.isEditMode = false;
            this.currentProjectId = null;

            this.messageService.add({
              severity: 'success',
              summary: 'تم التعديل بنجاح',
              detail: 'تم تعديل المشروع بنجاح',
            });

            const modal = bootstrap.Modal.getInstance(
              document.getElementById('addProjectModal')!
            );
            modal?.hide();
          },
          error: (err) => {
            console.error('فشل التعديل:', err);
            this.messageService.add({
              severity: 'error',
              summary: 'خطأ',
              detail: 'حدث خطأ أثناء تعديل المشروع',
            });
          },
        });
    }
  }

  editProject(projectId: number) {
    this.isEditMode = true;
    this.currentProjectId = projectId;

    this.projectService.getProjectById(projectId).subscribe({
      next: (data: any) => {
        this.projectData = data.result;

        this.addProjectForm.patchValue({
          name: this.projectData.name,
          startDate: this.projectData.startDate.split('T')[0],
          endDate: this.projectData.endDate?.split('T')[0],
          budget: this.projectData.budget,
          customerId: this.projectData.customerId,
          description: this.projectData.description,
          type: this.projectData.type,
          status: this.projectData.status,
          image: null,
          attachments: [],
        });
        const detailsModalEl = document.getElementById('projectDetailsModal');
        const detailsModal = bootstrap.Modal.getInstance(detailsModalEl!);
        detailsModal?.hide();

        const editModalEl = document.getElementById('addProjectModal');
        const editModal = new bootstrap.Modal(editModalEl!);
        editModal.show();
      },
      error: (err) => {
        console.error('فشل تحميل بيانات المشروع', err);
      },
    });
  }

  // get project by id
  getProjectById(projectId: number) {
    this.projectService.getProjectById(projectId).subscribe({
      next: (res: any) => {
        this.selectedProject = res.reset;
        console.log('selectedProject', this.selectedProject);
      },
      error: (err) => {
        console.error('Error fetching project by ID', err);
      },
    });
  }

  // Delete project
  deleteProject(projectId: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذا المشروع؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.projectService.deleteProject(projectId).subscribe({
          next: (res: any) => {
            this.loadProjects();
            if (res.isSuccess == true) {
              this.messageService.add({
                severity: 'success',
                summary: 'تم الحذف بنجاح',
                detail: 'تم حذف المشروع بنجاح',
              });
            } else {
              this.messageService.add({
                severity: 'error',
                summary: 'فشل الحذف',
                detail: 'فشل حذف المشروع',
              });
            }
          },
          error: (err) => {
            console.error('فشل الحذف:', err);
          },
        });
      }
    });
  }
  // ------------------
  // Helpers
  // ------------------
  getFileName(path: string): string {
    if (!path) return '';
    const parts = path.split('/');
    return parts[parts.length - 1];
  }

  isImage(fileName: string): boolean {
    return /\.(jpg|jpeg|png|gif|bmp|webp)$/i.test(fileName);
  }

  isPdf(fileName: string): boolean {
    return /\.pdf$/i.test(fileName);
  }

  // Pagination handlers

  goToPage(page: number) {
    const totalPages = Math.ceil(this.totalCount / this.pageSize);
    if (page < 1 || page > totalPages) return;
    this.currentPage = page;
    this.loadProjects();
  }

  onPageChange(event: any) {
    this.currentPage = event.pageIndex + 1;
    this.pageSize = event.pageSize;
    this.loadProjects();
  }
  get math() {
    return Math;
  }

  openActionsMenu(projectId: number, event: MouseEvent) {
    event.stopPropagation();
    console.log('فتح قائمة الإجراءات للمشروع رقم:', projectId);
  }
}
