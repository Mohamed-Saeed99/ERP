import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { HrService } from '../../../core/services/hr.service';
import Swal from 'sweetalert2';
import { MessageService } from 'primeng/api';
import { Punishment } from '../../../core/models/hr/Punishment';
declare var bootstrap: any;

@Component({
  selector: 'app-punishment',
  templateUrl: './punishment.component.html',
  styleUrls: ['./punishment.component.css'],
  providers: [MessageService],
})
export class PunishmentComponent implements OnInit {
  punishments: Punishment[] = [];
  filterPunishments: Punishment[] = [];
  searchText: string = '';
  currentPage: number = 1;
  pageSize: number = 10;
  totalPunishments: number = 0;
  sortDescending: boolean = true;
  loading: boolean = false;

  addPunishmentForm!: FormGroup;
  isEditMode: boolean = false;
  currentPunishmentId: number | null = null;

  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  employees: any[] = [];
  //
  userRole: string | null = null;

  constructor(
    private fb: FormBuilder,
    private hrService: HrService,
    private messageService: MessageService
  ) {
    this.addPunishmentForm = this.fb.group({
      staffId: ['', Validators.required],
      punishmentType: ['', Validators.required],
      reason: ['', Validators.required],
      date: [this.formatDateTimeLocal(new Date()), Validators.required],
      deductionAmount: [{ value: 0, disabled: true }],
    });
  }
  private formatDateTimeLocal(date: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');
    const yyyy = date.getFullYear();
    const MM = pad(date.getMonth() + 1);
    const dd = pad(date.getDate());
    const hh = pad(date.getHours());
    const mm = pad(date.getMinutes());

    return `${yyyy}-${MM}-${dd}T${hh}:${mm}`;
  }

  ngOnInit(): void {
    this.loadPunishments();
    this.loadEmployees();
    this.userRole = sessionStorage.getItem('role');
    this.addPunishmentForm
      .get('punishmentType')
      ?.valueChanges.subscribe((value) => {
        const amountControl = this.addPunishmentForm.get('deductionAmount');

        if (value === '1' || value === 'Deduction') {
          amountControl?.enable();
        } else {
          amountControl?.setValue(0);
          amountControl?.disable();
        }
      });
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe((values) => {
      this.filtersChanged.emit(values);
      this.applyLocalFilters(values);
    });
  }
  // ================= CRUD =================
  loadPunishments() {
    this.loading = true;
    this.hrService
      .getPunishments(
        this.currentPage,
        this.pageSize,
        this.searchText,
        this.sortDescending
      )
      .subscribe(
        (punishments) => {
          this.punishments = punishments;
          console.log('Loaded punishments:', this.punishments);
          this.filterPunishments = [...this.punishments];
          this.totalPunishments = this.punishments.length;
          this.loading = false;
          if (!this.filtersInitialized) {
            const types = Array.from(
              new Set(
                this.punishments.map((p) => p.punishmentType).filter(Boolean)
              )
            );
            this.filtersConfig = [
              {
                key: 'punishmentType',
                type: 'select',
                label: 'نوع العقوبة',
                options: types.map((t) => ({
                  name:
                    t === 'Warning' ? 'لفت نظر' : t === 'Deduction' ? 'خصم' : t,
                  value: t,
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
        (err) => {
          console.error('Error fetching punishments', err);
          this.loading = false;
        }
      );
  }

  addOrEditPunishment() {
    if (this.addPunishmentForm.invalid) {
      this.addPunishmentForm.markAllAsTouched();
      return;
    }

    const formValues = this.addPunishmentForm.getRawValue();
    const formData = new FormData();
    const punishmentDateTime = this.addPunishmentForm.value.date;

    formData.append('StaffId', formValues.staffId);
    formData.append('PunishmentType', formValues.punishmentType);
    formData.append('DeductionReason', formValues.reason || '');
    formData.append(
      'DeductionAmount',
      formValues.deductionAmount?.toString() || '0'
    );
    formData.append('PunishmentDate', punishmentDateTime);
    formData.append('Notes', formValues.reason || '');

    if (this.isEditMode && this.currentPunishmentId !== null) {
      this.hrService
        .updatePunishment(this.currentPunishmentId, formData)
        .subscribe({
          next: () => {
            this.loadPunishments();
            this.closeModalWithMessage('تم التعديل بنجاح', 'success');
          },
          error: (err) => console.error('فشل التعديل:', err),
        });
    } else {
      this.hrService.addPunishment(formData).subscribe({
        next: () => {
          this.loadPunishments();
          this.closeModalWithMessage('تم الإضافة بنجاح', 'success');
        },
        error: (err) => console.error('فشل الإضافة:', err),
      });
    }
  }

  editPunishment(id: any) {
    this.isEditMode = true;
    this.currentPunishmentId = id;
    console.log(this.punishments);
    console.log(this.addPunishmentForm);


    this.hrService.getPunishmentById(id).subscribe({
      next: (response: any) => {
        const p = response.result;
        console.log('Fetched punishment for edit:', p);
        this.addPunishmentForm.patchValue({
          staffId: p.staffId,
          punishmentType: p.punishmentType,
          reason: p.deductionReason || p.notes || '',
          date: p.punishmentDate,
          deductionAmount: p.deductionAmount,
        });
        console.log('Form patched with punishment data:', this.addPunishmentForm.value);

        if (p.punishmentType === 'Deduction') {
          this.addPunishmentForm.get('deductionAmount')?.enable();
        } else {
          this.addPunishmentForm.get('deductionAmount')?.disable();
        }


        const modal = new bootstrap.Modal(document.getElementById('addPunishmentModal')!);
        modal.show();
      },
      error: (err) => console.error('فشل تحميل بيانات العقوبة:', err),
    });
  }

  deletePunishment(id: any) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذه العقوبة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deletePunishment(id).subscribe({
          next: (res: any) => {
            this.loadPunishments();
            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: res?.message || 'تم حذف العقوبة بنجاح',
            });
          },
          error: (err) => console.error('فشل الحذف:', err),
        });
      }
    });
  }

  restorePunishment(id: any) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذه العقوبة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.hrService.deletePunishment(id).subscribe({
          next: (res: any) => {
            this.loadPunishments();
            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: res?.message || 'تم استعادة العقوبة بنجاح',
            });
          },
          error: (err) => console.error('فشل الاستعادة:', err),
        });
      }
    });
  }

  // ================= Pagination & Search =================
  onSearch() {
    this.currentPage = 1;
    this.loadPunishments();
  }

  onPageChange(page: number) {
    this.currentPage = page;
    this.loadPunishments();
  }

  // ================= Filters =================
  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterPunishments = this.punishments.filter((p) => {
      let matches = true;
      if (filters['punishmentType'])
        matches = matches && p.punishmentType === filters['punishmentType'];
      return matches;
    });
  }

  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

  // ================= Helpers =================
  getpunishmentType(punishmentType: string): string {
    const map: { [key: string]: string } = {
      Warning: 'لفت نظر',
      Deduction: 'خصم',
    };
    return map[punishmentType] || punishmentType;
  }

  closeModalWithMessage(msg: string, severity: 'success' | 'error') {
    const modalElement = document.getElementById('addPunishmentModal');
    if (modalElement) {
      const modalInstance = bootstrap.Modal.getInstance(modalElement);
      modalInstance?.hide();
    }
    this.messageService.add({ severity, summary: msg, detail: msg });
    this.resetForm();
  }

  resetForm() {
    this.addPunishmentForm.reset();
    this.addPunishmentForm.patchValue({
      staffId: '',
      punishmentType: '',
      deductionAmount: 0,
    });
    const amountControl = this.addPunishmentForm.get('deductionAmount');
    amountControl?.setValue(0);
    amountControl?.disable();
    this.isEditMode = false;
    this.currentPunishmentId = null;
  }

  trackByPunishment(index: number, item: Punishment) {
    return item.id;
  }
  loadEmployees() {
    this.hrService.getEmployees(1, 10000, '').subscribe({
      next: (res: any) => {
        console.log('Employee response:', res);
        this.employees = res.result.data;
        console.log('Employees:', this.employees);
      },
      error: (err: any) => {
        console.error('Error loading employees:', err);
      },
    });
  }
}
