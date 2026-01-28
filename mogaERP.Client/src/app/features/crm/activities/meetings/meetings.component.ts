import { Component, EventEmitter, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { CrmService } from '../../../../core/services/crm.service';
import { MessageService } from 'primeng/api';
import { Meetings } from '../../../../core/models/crm/meeting';
import { HrService } from '../../../../core/services/hr.service';
import { environment } from '../../../../../env/environment';
import Swal from 'sweetalert2';
declare var bootstrap: any;
@Component({
  selector: 'app-meetings',
  templateUrl: './meetings.component.html',
  styleUrl: './meetings.component.css',
  providers: [MessageService]
})
export class MeetingsComponent {
  baseUrlForMedia = environment.baseUrlForMedia;
  //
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
  currentMeetingId: number | null = null;
  isFilter: boolean = false;
  //
  meetings!: any;
  users: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  meetingForm!: FormGroup;
  //
  meetingData: any;
  //filter
  filtermeetings: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;
  constructor(private fb: FormBuilder, private crmService: CrmService, private messageService: MessageService, private hrService: HrService) {
    this.meetingForm = this.fb.group({
      subject: ['', Validators.required],
      scheduledDate: [this.formatDateTimeLocal(new Date()), Validators.required],
      endDate: ['', Validators.required],
      location: ['', Validators.required],
      description: [''],
      relatedToId: [null],
      relatedToType: ['', Validators.required],
      attendeeIds: [[], Validators.required],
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
    this.loadMeetings();
    this.loadUsers();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });
  }
  loadMeetings() {
    this.crmService.getAllMeetings(this.currentPage, this.pageSize, this.searchTerm).subscribe({
      next: (res) => {
        this.meetings = res.result.data;
        this.totalCount = res.result.totalCount;
        console.log(this.meetings);
        if (!this.filtersInitialized) {
          const locations = Array.from(new Set(this.meetings.map((t: { location: any; }) => t?.location).filter(Boolean)));
          const statuses = Array.from(new Set(this.meetings.map((t: { status: any; }) => t?.status).filter(Boolean)));

          this.filtersConfig = [
            { key: 'location', type: 'select', label: 'الموقع', options: locations.map(s => ({ name: s, value: s })) },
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
  trackByMeeting(index: number, meeting: Meetings) {
    return meeting.id;
  }
  addMeeting() {
    if (this.currentMeetingId && this.isEditMode) {
      this.crmService.updateMeeting(this.currentMeetingId, this.meetingForm.value).subscribe({
        next: (res) => {
          console.log(res);
          this.meetingForm.reset();
          this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم تحديث الاجتماع بنجاح' });
          this.loadMeetings();
        },
        error: (err) => {
          console.log(err);
          console.log("error", err.error.errors);

          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء تحديث الاجتماع' });
        }
      })
    } else {
      this.crmService.addMeeting(this.meetingForm.value).subscribe({
        next: (res) => {
          console.log(res);
          this.meetingForm.reset();
          this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم إضافة الاجتماع بنجاح' });
          this.loadMeetings();
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء إضافة الاجتماع' });
        }
      })
    }
  }
  editMeeting(id: number) {
    this.currentMeetingId = id;
    this.isEditMode = true;
    this.crmService.getMeetingById(id).subscribe({
      next: (res) => {
        this.meetingForm.patchValue(res.result);
        console.log(this.meetingForm.value);
        const modal = new bootstrap.Modal(document.getElementById('addMeetingModal')!);
        modal.show();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
      }
    })
  }
  deleteMeeting(id: number) {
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
        this.crmService.deleteMeeting(id).subscribe({
          next: (res: any) => {
            const meet = this.meetings.find((d: any) => d.id === id);
            if (meet) meet.isDeleted = true;

            this.messageService.add({
              severity: 'success',
              summary: 'تم الحذف',
              detail: res?.message || 'تم حذف القسم بنجاح',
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
  restoreMeeting(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذا القسم؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.crmService.deleteMeeting(id).subscribe({
          next: (res: any) => {
            const meet = this.meetings.find((d: any) => d.id === id);
            if (meet) meet.isDeleted = false;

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
  // Helpers
  getDisplayedAttendees(attendees: any[], maxToShow: number = 3) {
    return attendees.slice(0, maxToShow);
  }

  getHiddenAttendees(attendees: any[], maxToShow: number = 3) {
    return attendees.length > maxToShow ? attendees.slice(maxToShow) : [];
  }
  getHiddenAttendeesTooltip(attendees: any[], maxToShow = 3): string {
    return this.getHiddenAttendees(attendees, maxToShow)
      .map(a => a.fullName)
      .join(', ');
  }

  getImageUrl(imagePath: string): string {
    return `${environment.baseUrlForMedia}${imagePath}`;
  }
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
  resetForm() {
    this.meetingForm.reset();
    this.isEditMode = false;
    this.currentMeetingId = null;
  }
  // Pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadMeetings();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadMeetings();
  }
  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filtermeetings = this.meetings.filter((meeting: any) => {
      let matches = true;

      if (filters['location']) {
        matches = matches && meeting.location === filters['location'];
      }
      if (filters['status']) {
        matches = matches && meeting.status === filters['status'];
      }

      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
