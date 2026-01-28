import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HrService } from '../../../core/services/hr.service';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
declare var bootstrap: any;

@Component({
  selector: 'app-vacation',
  templateUrl: './vacation.component.html',
  styleUrl: './vacation.component.css',
  providers: [MessageService],
})
export class VacationComponent implements OnInit {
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

  // === States ===
  isEditMode: boolean = false;
  currentVacationId: number | null = null;
  vacations: any[] = [];
  filterVacations: any[] = [];
  searchTerm: string = '';
  isFilterOpen: boolean = false;
  private filtersInitialized = false;

  // === Forms ===
  addVacationForm!: FormGroup;
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();

  vacationTypes: any[] = [];

  employees: any[] = [];

  // pagination
  totalCount!: number;
  currentPage: number = 1;
  pageSize: number = 16;
  //
  userRole: string | null = null;

  constructor(
    private fb: FormBuilder,
    private hrService: HrService,
    private messageService: MessageService
  ) {
    this.addVacationForm = this.fb.group({
      employeeId: [null, Validators.required],
      type: [null, Validators.required],
      FromDate: ['', Validators.required],
      ToDate: ['', Validators.required],
      reason: ['', Validators.required],
    });
  }

  ngOnInit() {
    this.loadVacations();
    this.loadVacationTypes();
    this.loadEmployees();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
    });
  }

  // === CRUD ===

  loadVacations() {
    this.hrService
      .getAllEmployeeVacations(this.currentPage, this.pageSize)
      .subscribe({
        next: (res: any) => {
          this.vacations = res.result?.data || [];
          this.totalCount = res.result?.totalCount || 0;
          console.log('Vacations:', this.vacations);

          if (!this.filtersInitialized) {
            const types = Array.from(
              new Set(this.vacations.map((t: any) => t.type))
            );

            this.filtersConfig = [
              {
                key: 'type',
                type: 'select',
                label: 'نوع الإجازة',
                options: types.map((s) => ({ name: s, value: s })),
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
          console.error('Error fetching vacations', err);
        },
      });
  }

  loadVacationTypes() {
    this.hrService.getVacationTypes().subscribe({
      next: (res: any) => {
        console.log('Vacation types response:', res);
        this.vacationTypes = res;
      },
      error: (err) => {
        console.error('Error loading vacation types:', err);
      },
    });
  }




  loadEmployees() {
    this.hrService.getEmployees(1, 10000, '').subscribe({
      next: (res: any) => {
        this.employees = res.result.data;
        console.log('Employees:', this.employees);
      },
      error: (err: any) => {
        console.error('Error loading employees:', err);
      },
    });
  }
  addVacation() {
    if (this.addVacationForm.invalid) {
      this.addVacationForm.markAllAsTouched();
      return;
    }

    const formData = this.addVacationForm.value;

    const payload = {
      type: formData.type,
      fromDate: new Date(formData.FromDate).toISOString(),
      toDate: new Date(formData.ToDate).toISOString(),
      lastDayWork: new Date(formData.FromDate).toISOString(),
      notes: formData.reason || ''
    };
    console.log(' Payload for add/edit vacation:', payload);

    if (this.isEditMode && this.currentVacationId !== null) {
      const editPayload = {
        ...payload,
        vacationId: this.currentVacationId,
      };

      console.log(' Current vacation ID:', this.currentVacationId);
      console.log(' Editing payload:', editPayload);

      this.hrService.editVacation(editPayload).subscribe({
        next: (res: any) => {
          this.loadVacations();
          this.resetForm();
          this.messageService.add({
            severity: 'success',
            summary: 'تم التعديل بنجاح',
            detail: 'تم تعديل الإجازة بنجاح',
          });
          this.closeModal();
        },
        error: (err) => console.error(' فشل تعديل الإجازة:', err),
      });
    } else {
      console.log(' Adding payload:', payload);
      this.hrService.addVacation(formData.employeeId, payload).subscribe({
        next: (res: any) => {
          this.loadVacations();
          this.resetForm();
          if (res.isSuccess) {
            this.messageService.add({
              severity: 'success',
              summary: 'تمت الإضافة بنجاح',
              detail: 'تمت إضافة الإجازة بنجاح',
            });
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل الإضافة',
              detail: 'فشل إضافة الإجازة',
            });
          }
          this.closeModal();
        },
        error: (err) => console.error(' فشل إضافة الإجازة:', err),
      });
    }
  }

  editVacation(vacation: any) {
    console.log(' Vacation object:', vacation);

    this.isEditMode = true;

    this.currentVacationId =
      vacation.vacationId || vacation.VacationId || vacation.id || vacation.Id;
    const arabicTypeName = this.vacationTypeMap[vacation.type];
    const typeId = this.vacationTypes.find(vt => vt.name === arabicTypeName)?.id ?? null;


    this.addVacationForm.patchValue({
      employeeId: vacation.employeeId,
      type: typeId,
      FromDate: vacation.fromDate || vacation.FromDate,
      ToDate: vacation.toDate || vacation.ToDate,
      reason: vacation.notes || vacation.Notes,
    });

    const modal = new bootstrap.Modal(
      document.getElementById('addVacationModal')!
    );
    modal.show();
  }

  deleteVacation(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذه الإجازة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteVacation(id).subscribe({

          next: (res: any) => {
            this.loadVacations();
            const vac = this.vacations.find((v: any) => v.id === id);
            if (vac) vac.isDeleted = true;

            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: res?.message || 'تم حذف الإجازة بنجاح',
            });
          },
          error: (err: any) => {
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

  restoreVacation(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذه الإجازة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deleteVacation(id).subscribe({
          next: (res: any) => {
            this.loadVacations();
            const vac = this.vacations.find((v: any) => v.id === id);
            if (vac) vac.isDeleted = false;

            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: res?.message || 'تم استعادة الإجازة بنجاح',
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

  approveVacation(vacationId: number, employeeId: number, approve: boolean) {
    this.hrService.approveVacation(vacationId, employeeId, approve).subscribe({
      next: (res: any) => {
        this.loadVacations();
        this.messageService.add({
          severity: 'success',
          summary: approve ? 'تم اعتماد الإجازة' : 'تم رفض الإجازة',
          detail: approve ? 'تمت الموافقة على الإجازة' : 'تم رفض الطلب',
        });
      },
      error: (err) => console.error('فشل اعتماد الإجازة:', err),
    });
  }

  // === Helpers ===

  resetForm() {
    this.addVacationForm.reset();
    this.isEditMode = false;
    this.currentVacationId = null;
  }

  closeModal() {
    const modalElement = document.getElementById('addVacationModal');
    if (modalElement) {
      const modalInstance = bootstrap.Modal.getInstance(modalElement);
      modalInstance?.hide();
    }
  }

  getStatusName(status: string): string {
    const map: { [key: string]: string } = {
      Pending: 'قيد الانتظار',
      Approved: 'معتمدة',
      Rejected: 'مرفوضة',
    };
    return map[status] || status;
  }

  getStatusDotClass(status: string): string {
    switch (status) {
      case 'Approved':
        return 'bg-success';
      case 'Rejected':
        return 'bg-danger';
      case 'Pending':
        return 'bg-warning';
      default:
        return 'bg-secondary';
    }
  }
  vacationTypeMap: { [key: string]: string } = {
    SickLeave: 'مرضية',
    EmergencyLeave: 'طارئة',
    MarriageLeave: 'زواج',
    BereavementLeave: 'وفاة',
    MaternityLeave: 'وضع',
    AnnualLeave: 'سنوية',
    TravelLeave: 'سفر',
    StudyLeave: 'دراسية',
    PaternityLeave: 'أبوة',
  };

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterVacations = this.vacations.filter((vacation: any) => {
      let matches = true;
      if (filters['type']) {
        matches = matches && vacation.type === filters['type'];
      }
      return matches;
    });
  }

  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

  // pagination
  goToPage(page: number) {
    if (page < 1 || page > this.totalPages()) return;
    this.currentPage = page;
    this.loadVacations();
  }

  pagesArray(): number[] {
    return Array.from({ length: this.totalPages() }, (_, i) => i + 1);
  }

  totalPages(): number {
    return Math.ceil(this.totalCount / this.pageSize);
  }

  search() {
    this.currentPage = 1;
    this.loadVacations();
  }
}
