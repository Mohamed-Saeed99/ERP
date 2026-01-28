import { Call } from '../../../../core/models/crm/call';
import { Component, EventEmitter, Output } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { CrmService } from '../../../../core/services/crm.service';
import { HrService } from '../../../../core/services/hr.service';
import Swal from 'sweetalert2';
declare var bootstrap: any;
@Component({
  selector: 'app-calls',
  templateUrl: './calls.component.html',
  styleUrl: './calls.component.css',
  providers: [MessageService]
})
export class CallsComponent {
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
  currentCallId: number | null = null;
  isFilter: boolean = false;
  //
  calls!: any;
  users: any[] = [];

  // pagination state
  pageSize: number = 16;
  totalCount: number = 100;
  currentPage: number = 1;

  searchTerm: string = '';
  //
  callForm!: FormGroup;
  //
  callData: any;
  callTypes: any[] = [];
  //filter
  filtercalls: any[] = [];
  filterForm!: FormGroup;
  filtersConfig: any[] = [];
  @Output() filtersChanged = new EventEmitter<any>();
  isFilterOpen: boolean = false;
  private filtersInitialized = false;
  //
  userRole: string | null = null;




  constructor(private fb: FormBuilder, private crmService: CrmService, private messageService: MessageService, private hrService: HrService) {
    this.callForm = this.fb.group({
      subject: ['', Validators.required],
      scheduledDate: [this.formatDateTimeLocal(new Date()), Validators.required],
      callType: ['', Validators.required],
      durationInSeconds: ['', Validators.required],
      notes: [''],
      relatedToId: [null],
      relatedToType: ['', Validators.required],
      assignedToId: [null, Validators.required],
      outcome: ['']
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
    this.loadCalls();
    this.loadUsers();
    this.loadCallTypes();
    this.userRole = sessionStorage.getItem('role');
    this.filterForm = this.fb.group({});
    this.filterForm.valueChanges.subscribe(values => {
      this.filtersChanged.emit(values);
    });
  }
  loadCalls() {
    this.crmService.getAllCalls(this.currentPage, this.pageSize, this.searchTerm).subscribe({
      next: (res) => {
        this.calls = res.result;
        this.totalCount = res.result.length;
        console.log(this.calls);
        if (!this.filtersInitialized) {
          const relatedToTypes = Array.from(new Set(this.calls.map((t: { relatedToType: any; }) => t?.relatedToType).filter(Boolean)));
          this.filtersConfig = [
            { key: 'relatedToType', type: 'select', label: 'نوع المكالمة', options: relatedToTypes.map(s => ({ name: s, value: s })) },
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
  trackByCall(index: number, call: Call) {
    return call.id;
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
  loadCallTypes() {
    this.crmService.getCallTypes().subscribe({
      next: (res: any) => {
        console.log('Call types response:', res);
        this.callTypes = res;
      },
      error: (err: any) => {
        console.error('Error loading vacation types:', err);
      },
    });
  }
  addCall() {
    if (this.currentCallId && this.isEditMode) {
      this.crmService.updateCall(this.currentCallId, this.callForm.value).subscribe({
        next: (res) => {
          console.log(res);
          this.callForm.reset();
          this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم تحديث المكالمة بنجاح' });
          this.loadCalls();
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء تحديث المكالمة' });
        }
      })
    } else {
      this.crmService.addCall(this.callForm.value).subscribe({
        next: (res) => {
          console.log(res);
          this.callForm.reset();
          this.messageService.add({ severity: 'success', summary: 'نجاح', detail: 'تم إضافة المكالمة بنجاح' });
          this.loadCalls();
        },
        error: (err) => {
          console.log(err);
          this.messageService.add({ severity: 'error', summary: 'خطأ', detail: 'حدث خطأ أثناء إضافة المكالمة' });
        }
      })
    }
  }
  editCall(id: number) {
    this.currentCallId = id;
    this.isEditMode = true;
    this.crmService.getCallById(id).subscribe({

      next: (res) => {
        const data = res.result;
        console.log('Call data to edit:', data);

        this.callForm.patchValue({
          ...data,
          callType: data.callType,
          relatedToId: data.relatedTo?.id ?? data.relatedToId,
          relatedToType: data.relatedToType || '',
          assignedToId: data.assignedTo?.id ?? data.assignedToId,
        });
        console.log(this.callForm.value.callType);


        console.log(this.callForm.value);
        const modal = new bootstrap.Modal(document.getElementById('addCallModal')!);
        modal.show();
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'خطأ', detail: err.error.message });
      }
    })
  }
  deleteCall(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد حذف هذه المكالمة؟',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، حذف',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.crmService.deleteCall(id).subscribe({
          next: (res: any) => {
            console.log('تم الحذف بنجاح:', res);
            const call = this.calls.find((d: any) => d.id === id);
            if (call) call.isDeleted = true;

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
  restoreCall(id: number) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      background: 'var(--sidebar-bg)',
      color: 'var(--text-color-2)',
      text: 'هل تريد استعادة هذه المكالمة',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم، استعادة',
      cancelButtonText: 'إلغاء',
    }).then((result) => {
      if (result.isConfirmed) {
        this.crmService.deleteCall(id).subscribe({
          next: (res: any) => {
            const call = this.calls.find((d: any) => d.id === id);
            if (call) call.isDeleted = false;

            this.messageService.add({
              severity: 'success',
              summary: 'تمت الاستعادة',
              detail: 'تم استعادة المكالمة بنجاح',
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
    this.callForm.reset();
    this.isEditMode = false;
    this.currentCallId = null;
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
  callTypeMap: { [key: string]: string } = {
    Incoming: 'واردة',
    Outgoing: 'صادرة',
  };
  // Pagination
  goToPage(page: number) {
    this.currentPage = page;
    this.loadCalls();
  }
  get math() {
    return Math;
  }
  search() {
    this.currentPage = 1;
    this.loadCalls();
  }

  //filter

  applyLocalFilters(filters: { [key: string]: any }) {
    this.filtercalls = this.calls.filter((call: any) => {
      let matches = true;

      if (filters['relatedToType']) {
        matches = matches && call.relatedToType === filters['relatedToType'];
      }
      return matches;
    });
  }
  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }
}
