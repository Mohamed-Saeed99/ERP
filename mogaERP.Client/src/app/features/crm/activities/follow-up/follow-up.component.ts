import { Component, EventEmitter, Output } from '@angular/core';
import { FollowUp } from '../../../../core/models/crm/follow-up';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CrmService } from '../../../../core/services/crm.service';
import { MessageService } from 'primeng/api';
import { HrService } from '../../../../core/services/hr.service';
import Swal from 'sweetalert2';
declare var bootstrap: any;
@Component({
  selector: 'app-follow-up',
  templateUrl: './follow-up.component.html',
  styleUrl: './follow-up.component.css',
  providers: [MessageService]
})
export class FollowUpComponent {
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
  currentFollowUpId: number | null = null;
  isFilter: boolean = false;
  //
  followUps!: any;
  users: any[] = [];
  Outcomes: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  followUpForm!: FormGroup;
  //
  followUpData: any;
  //filter
  filterfollowUps: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;
  constructor(private fb: FormBuilder, private crmService: CrmService, private messageService: MessageService, private hrService: HrService) {

    this.followUpForm = this.fb.group({
      subject: ['', Validators.required],
      customerName: ['', Validators.required],
      customerPhone: [
        '',
        [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)],
      ],
      description: [''],
      scheduledDate: [this.formatDateTimeLocal(new Date()), Validators.required],
      followUpDate: ['', Validators.required],
      Outcome: ['', Validators.required],
      nextAction: ['', Validators.required],
      relatedToId: [null],
      relatedToType: ['', Validators.required],
      assignedToId: [null, Validators.required]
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
    this.loadFollowUps();
    this.loadUsers();
    this.loadOutcomes();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });
  }
  loadFollowUps() {
    this.crmService.getAllFollowUps(this.currentPage, this.pageSize, this.searchTerm).subscribe({
      next: (res) => {
        this.followUps = res.result;
        this.totalCount = res.result.length;
        console.log(this.followUps);
        if (!this.filtersInitialized) {
          const nextActions = Array.from(new Set(this.followUps.map((t: { nextAction: any; }) => t?.nextAction).filter(Boolean)));
          const statuses = Array.from(new Set(this.followUps.map((t: { status: any; }) => t?.status).filter(Boolean)));

          this.filtersConfig = [
            { key: 'nextAction', type: 'select', label: 'العملية القادمة', options: nextActions.map(s => ({ name: s, value: s })) },
            {
              key: 'status', type: 'select', label: 'الحالة', options: statuses.map(p => ({
                name: p === 'Scheduled' ? 'قيد الانتظار' : p,
                value: p
              }))
            },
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
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
      }
    })
  }
  loadUsers() {
    this.hrService.getEmployees(1, 100, '').subscribe({
      next: (res: any) => {
        this.users = res.result.data;
        console.log(this.users);
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
      }
    })
  }
  getUserNameById(userId: number | null): string {
    if (!userId) return '';
    const user = this.users.find(u => u.id === userId);
    return user ? user.fullName : '';
  }

  loadOutcomes() {
    this.crmService.getOutcomes().subscribe({
      next: (res: any) => {
        console.log('Outcomes response:', res);
        this.Outcomes = res;
      },
      error: (err: any) => {
        console.error('Error loading Outcomes:', err);
      },
    });
  }
  trackByFollowUp(index: number, followUp: FollowUp) {
    return followUp.id;
  }
  addFollowUp() {
    if (this.followUpForm.invalid) {
      this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'يرجى تعبئة جميع الحقول المطلوبة' });
      return;
    }

    const payload = {
      ...this.followUpForm.value,
      scheduledDate: new Date(this.followUpForm.value.scheduledDate).toISOString(),
      followUpDate: new Date(this.followUpForm.value.followUpDate).toISOString(),
      assignedToId: this.followUpForm.value.assignedToId?.toString(),
      relatedToType: this.followUpForm.value.relatedToType || 'Leads'
    };

    if (this.currentFollowUpId && this.isEditMode) {
      this.crmService.updateFollowUp(this.currentFollowUpId, payload).subscribe({
        next: (res) => {
          console.log(res);
          this.followUpForm.reset();
          this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم تحديث المتابعة بنجاح' });
          this.loadFollowUps();
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء تحديث المتابعة' });
        }
      });
    } else {
      this.crmService.addFollowUp(payload).subscribe({
        next: (res) => {
          console.log(res);
          this.followUpForm.reset();
          this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم إضافة المتابعة بنجاح' });
          this.loadFollowUps();
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء إضافة المتابعة' });
        }
      });
    }
  }

  editFollowUp(id: number) {
    this.currentFollowUpId = id;
    this.isEditMode = true;
    this.crmService.getFollowUpById(id).subscribe({
      next: (res) => {
        console.log('patch res', res);
        const arabicTypeName = this.outcomeMap[res.outcome];
        const typeId = this.Outcomes.find(vt => vt.name === arabicTypeName)?.id ?? null;
        this.followUpForm.patchValue({
          ...res.result,
          Outcome: this.Outcomes.find(o => o.name === res.result.outcome)?.id ?? null,
        });

        console.log(this.followUpForm.value);
        const modal = new bootstrap.Modal(document.getElementById('addFollowUpModal')!);
        modal.show();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
      }
    })
  }
  deleteFollowUp(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذه المتابعة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.crmService.deleteFollowUp(id).subscribe({
          next: (res: any) => {
            const followUp = this.followUps.find((d: any) => d.id === id);
            if (followUp) followUp.isDeleted = true;

            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: res?.message || 'تم حذف المتابعة بنجاح',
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
  restoreFollowUp(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذه المتابعة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.crmService.deleteFollowUp(id).subscribe({
          next: (res: any) => {
            const followUp = this.followUps.find((d: any) => d.id === id);
            if (followUp) followUp.isDeleted = false;

            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: 'تم استعادة الاجتماع بنجاح',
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

  resetForm() {
    this.followUpForm.reset();
    this.isEditMode = false;
    this.currentFollowUpId = null;
  }
  // Helpers
  getStatusDotClass(status: string) {
    switch (status) {
      case 'Completed':
        return 'bg-success';
      case 'Canceled':
        return 'bg-danger';
      case 'Scheduled':
        return 'bg-warning';
      default:
        return 'bg-secondary';
    }
  }
  getStatusName(status: string) {
    switch (status) {
      case 'Completed':
        return 'تم الانتهاء';
      case 'Canceled':
        return 'تم الالغاء';
      case 'Scheduled':
        return 'قيد الانتظار';
      default:
        return 'غير معروف';
    }
  }
  outcomeMap: { [key: string]: string } = {
    Successful: 'ناجحة',
    Unsuccessful: 'غير ناجحة',
    NoAnswer: 'لا يوجد رد'
  };
  // Pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadFollowUps();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadFollowUps();
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filterfollowUps = this.followUps.filter((followUp: any) => {
      let matches = true;

      if (filters['nextAction']) {
        matches = matches && followUp.nextAction === filters['nextAction'];
      }
      if (filters['status']) {
        matches = matches && followUp.status === filters['status'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
