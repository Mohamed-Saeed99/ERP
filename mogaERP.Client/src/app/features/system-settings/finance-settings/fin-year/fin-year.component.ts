import { Component } from '@angular/core';
import { AbstractControl, FormBuilder, FormGroup, ValidationErrors, Validators } from '@angular/forms';
import Swal from 'sweetalert2';
import { FinanceService } from '../../../../core/services/finance.service';

@Component({
  selector: 'app-fin-year',
  templateUrl: './fin-year.component.html',
  styleUrl: './fin-year.component.css'
})
export class FinYearComponent {
  financialYearForm!: FormGroup;
  // Dates new financialYear
  startOfYear: string;
  midOfYear: string;
  endOfYear: string;
  midOfNextYear: string;
  //
  userRole: string | null = null;

  constructor(private fb: FormBuilder, private financialService: FinanceService) {

    const today = new Date();
    const year = today.getFullYear();

    this.startOfYear = `${year}-01-01`;
    this.midOfYear = `${year}-07-01`;
    this.endOfYear = `${year}-12-31`;
    this.midOfNextYear = `${year + 1}-06-30`;

  }
  ngOnInit() {
    this.userRole = sessionStorage.getItem('role');
    this.financialYearForm = this.fb.group({
      startDate: [null, Validators.required],
      endDate: [null, Validators.required]
    });
  }

  validateDateRange(group: AbstractControl): ValidationErrors | null {
    const start = group.get('startDate')?.value;
    const end = group.get('endDate')?.value;

    if (start && end && new Date(end) < new Date(start)) {
      return { invalidRange: true };
    }
    return null;
  }

  submitFinancialYear() {
    Swal.fire({
      title: 'هل تريد إنشاء السنة المالية؟',
      html: `
        برجاء مراعاة الآتي قبل بدء إنشاء السنة المالية الجديدة:<br>
        1- إقفال آخر حركة خزينة بالسنة المالية المنتهية<br>
        2- ترحيل جميع قيود اليومية لحسابات الأستاذ<br>
        3- إقفال السنة المالية المنتهية<br>
        <br>
        <strong>ملاحظة:</strong> يُرجى العلم أنه بعد الضغط على زر "إنشاء سنة مالية جديدة" لا يمكن التراجع نهائيًا.
      `,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم , إنشاء',
      cancelButtonText: 'إلغاء'
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.postFiscalYear(this.financialYearForm.value).subscribe({
          next: (res: any) => {
            console.log(res);
            this.financialYearForm.reset();
            Swal.fire('تم إنشاء السنة المالية بنجاح', '', 'success');
          },
          error: (err: any) => {
            console.error('فشل الإضافة:', err);
            Swal.fire('فشل إنشاء السنة المالية', '', 'error');
          }
        });
      }
    });
  }


  data!: any;
  closeFinancialYear() {
    Swal.fire({
      title: 'هل تريد إغلاق السنة المالية؟',
      html: `
        برجاء مراعاة الآتي قبل بدء إغلاق السنة المالية الجديدة:<br>
        1- إقفال آخر حركة خزينة بالسنة المالية المنتهية<br>
        2- ترحيل جميع قيود اليومية لحسابات الأستاذ<br>
        3- إقفال السنة المالية المنتهية<br>
        <br>
        <strong>ملاحظة:</strong> يُرجى العلم أنه بعد الضغط على زر "إنشاء سنة مالية جديدة" لا يمكن التراجع نهائيًا.
      `,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'نعم , إغلاق',
      cancelButtonText: 'إلغاء'
    }).then((result) => {
      if (result.isConfirmed) {
        this.financialService.closeFiscalYear(this.data).subscribe({
          next: (res: any) => {
            console.log(res);
            Swal.fire('تم إغلاق السنة المالية بنجاح', '', 'success');
          },
          error: (err: any) => {
            console.error('فشل الإضافة:', err);
            Swal.fire('فشل إغلاق السنة المالية', '', 'error');
          }
        });
      }
    });
  }
}
