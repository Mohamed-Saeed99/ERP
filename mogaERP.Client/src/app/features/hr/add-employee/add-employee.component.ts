import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { MessageService } from 'primeng/api';
import { forkJoin } from 'rxjs';
import { HrService } from '../../../core/services/hr.service';
import { passwordComplexityValidator } from '../../../core/validators/passwordLogin-validator';

@Component({
  selector: 'app-add-employee',
  templateUrl: './add-employee.component.html',
  styleUrl: './add-employee.component.css',
  providers: [MessageService],
})
export class AddEmployeeComponent {
  employeeForm: FormGroup;
  avatarFile: File | null = null;
  avatarPreview: any = null;
  selectedFiles: any[] = [];
  //
  jobDepartments: any;
  jobTitles: any;
  // jobTypes: any;
  jobLevels: any;
  branches: any;
  filteredJobTitles: any;
  netSalary!: number;
  //
  employeeId!: number;
  constructor(
    private fb: FormBuilder,
    private hrService: HrService,
    private messageService: MessageService,
    private router: Router,
    public route: ActivatedRoute,
  ) {
    this.route.queryParams.subscribe((params) => {
      const employeeId = params['id'];
      if (employeeId) {
        this.loadEmployeeData(employeeId);
      }
    });
    this.employeeForm = this.fb.group({
      fullName: ['', Validators.required],
      nationalId: [
        '',
        [Validators.required, Validators.pattern(/^[0-9]{14}$/)],
      ],
      code: [null],
      gender: ['', Validators.required],
      maritalStatus: ['', Validators.required],
      birthDate: ['', Validators.required],
      //
      phoneNumber: [
        '',
        [Validators.required, Validators.pattern(/^01[0125][0-9]{8}$/)],
      ],
      email: ['', [Validators.required, Validators.email]],
      address: ['', Validators.required],
      //
      branchId: [''],
      basicSalary: [null, Validators.required],
      allowances: [null, [Validators.required, Validators.min(0)]],
      tax: [
        null,
        [Validators.required, Validators.min(0), Validators.max(100)],
      ],
      insurance: [
        null,
        [Validators.required, Validators.min(0), Validators.max(100)],
      ],
      annualDays: [
        null,
        [Validators.required, Validators.min(0), Validators.max(30)],
      ],
      //
      status: ['Active', Validators.required],
      notes: [''],
      Files: [null],
      Avatar: [''],
      //
      JobDepartmentId: ['', Validators.required],
      Role: ['', Validators.required],
      JobTitleId: [{ value: '', disabled: true }, Validators.required],
      JobType: ['', Validators.required],
      hireDate: ['', Validators.required],
      //
      isAuthorized: [null, Validators.required],
      userName: [''],
      password: [
        '',
        [
          Validators.required,
          Validators.minLength(8),
          passwordComplexityValidator,
        ],
      ],
    });

    this.employeeForm
      .get('basicSalary')!
      .valueChanges.subscribe(() => this.calculateNetSalary());
    this.employeeForm
      .get('tax')!
      .valueChanges.subscribe(() => this.calculateNetSalary());
    this.employeeForm
      .get('insurance')!
      .valueChanges.subscribe(() => this.calculateNetSalary());
    this.employeeForm
      .get('allowances')!
      .valueChanges.subscribe(() => this.calculateNetSalary());
  }
  calculateNetSalary() {
    const salary = Number(this.employeeForm.get('basicSalary')?.value);
    const taxPercent = Number(this.employeeForm.get('tax')?.value);
    const insurancePercent = Number(this.employeeForm.get('insurance')?.value);
    const allowances = Number(this.employeeForm.get('allowances')?.value);
    if (!salary || isNaN(taxPercent) || isNaN(insurancePercent)) {
      this.netSalary = 0;
      return;
    }
    const taxAmount = salary * (taxPercent / 100);
    const insuranceAmount = salary * (insurancePercent / 100);
    this.netSalary = salary - taxAmount - insuranceAmount + allowances;
    const shouldDisable = this.netSalary <= 0;
    const isDisabled = this.employeeForm.disabled;
    if (shouldDisable) {
      this.employeeForm.get('basicSalary')?.setErrors({ invalid: true });
    } else {
      this.employeeForm.get('basicSalary')?.setErrors(null);
    }
  }

  ngOnInit() {
    this.employeeForm.get('isAuthorized')?.valueChanges.subscribe((value) => {
      const userNameControl = this.employeeForm.get('userName');
      const passwordControl = this.employeeForm.get('password');
      if (value === true) {
        userNameControl?.setValidators([Validators.required]);
        passwordControl?.setValidators([Validators.required]);
      } else {
        userNameControl?.clearValidators();
        passwordControl?.clearValidators();
        userNameControl?.reset();
        passwordControl?.reset();
      }
      userNameControl?.updateValueAndValidity();
      passwordControl?.updateValueAndValidity();
    });
    this.employeeForm
      .get('JobDepartmentId')
      ?.valueChanges.subscribe((value) => {
        const jobTitleControl = this.employeeForm.get('JobTitleId');
        jobTitleControl?.setValue('');
        if (value) {
          this.filteredJobTitles = this.jobTitles.filter(
            (title: any) => title.jobDepartmentId === parseInt(value),
          );
          jobTitleControl?.enable();
        } else {
          this.filteredJobTitles = [];
          jobTitleControl?.disable();
        }
      });
    this.loadStaffData();
    this.employeeForm
      .get('isAuthorized')
      ?.valueChanges.subscribe((authorized) => {
        const passwordControl = this.employeeForm.get('password');
        if (!passwordControl) return;

        if (authorized) {
          passwordControl.setValidators([
            Validators.required,
            Validators.minLength(8),
            passwordComplexityValidator,
          ]);
        } else {
          passwordControl.clearValidators();
          passwordControl.reset();
        }
        passwordControl.updateValueAndValidity({ emitEvent: false });
        passwordControl.markAsTouched();
        passwordControl.markAsDirty();
      });
  }

  onAvatarSelected(event: any) {
    const file = event.target.files[0];
    if (file) {
      this.avatarFile = file;
      this.employeeForm.patchValue({ Avatar: file });
      this.employeeForm.get('Avatar')?.updateValueAndValidity();
      const reader = new FileReader();
      reader.onload = () => (this.avatarPreview = reader.result);
      reader.readAsDataURL(file);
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

  onSubmit() {
    console.log(this.employeeForm.value);
    console.log(this.employeeId);

    if (this.employeeForm.invalid) {
      this.messageService.add({
        severity: 'error',
        summary: 'فشل',
        detail: 'يرجى ملء جميع الحقول المطلوبة بشكل صحيح',
      });
      return;
    }
    const formData = new FormData();

    this.selectedFiles?.forEach((file, index) => {
      formData.append(`Files[${index}]`, file, file.name);
    });

    const avatarControl = this.employeeForm.get('Avatar');
    console.log('Avatar Control Value:', avatarControl?.value);
    if (avatarControl && avatarControl.value instanceof File) {
      console.log('Appending avatar to FormData:', avatarControl.value);
      formData.append('Avatar', avatarControl.value);
    } else {
      console.log('No avatar selected or value is not a File');
    }

    Object.keys(this.employeeForm.controls).forEach((key) => {
      if (key !== 'Avatar') {
        const value = this.employeeForm.get(key)?.value ?? '';
        console.log(`Appending field ${key}:`, value);
        formData.append(key, value);
      }
    });

    console.log('FormData entries before sending:');
    formData.forEach((value, key) => {
      console.log(key, value);
    });
    if (this.employeeId) {
      this.hrService.updateEmployee(this.employeeId, formData).subscribe({
        next: (res: any) => {
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'نجاح',
              detail: 'تم تعديل بيانات الموظف بنجاح',
            });
            setTimeout(() => {
              this.router.navigate(['/hr/employees']);
            }, 1000);
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل',
              detail: 'فشل في تعديل بيانات الموظف',
            });
            console.log('update', res);
          }
        },
        error: (res) => {
          this.messageService.add({
            severity: 'error',
            summary: 'فشل',
            detail: res.message,
          });
        },
      });
    } else {
      this.hrService.addEmployee(formData).subscribe({
        next: (res: any) => {
          if (res.isSuccess === true) {
            this.messageService.add({
              severity: 'success',
              summary: 'نجاح',
              detail: 'تم إضافة الموظف بنجاح',
            });
            setTimeout(() => {
              this.router.navigate(['/hr/employees']);
            }, 1000);
          } else {
            this.messageService.add({
              severity: 'error',
              summary: 'فشل',

              detail: res.message,
            });
            console.log('add', res);
          }
        },
        error: (err) => {
          console.error('فشل الإضافة:', err);
          this.messageService.add({
            severity: 'error',
            summary: 'فشل',
            detail: err.userMessage,
          });
        },
      });
    }
  }

  loadStaffData() {
    forkJoin({
      jobDepartments: this.hrService.getDepartments(''),
      jobTitles: this.hrService.getTitles(''),
      // jobTypes: this.hrService.getTypes(''),
      jobLevels: this.hrService.getLevels(''),
      // branches: this.hrService.GetBranches()
    }).subscribe({
      next: (data: any) => {
        this.jobDepartments = data.jobDepartments.result;
        // this.jobTypes = data.jobTypes.result;
        this.jobTitles = data.jobTitles.result;
        this.jobLevels = data.jobLevels.result;
        // this.branches = data.branches.results;
        console.log(data);

        if (this.employeeData?.jobDepartmentId) {
          this.onDepartmentChange(this.employeeData.jobDepartmentId);
          this.employeeForm.patchValue({
            JobTitleId: this.employeeData.jobTitleId,
          });
        }
      },
      error: (error) => {
        console.error(error);
      },
    });
  }

  //
  employeeData: any;
  loadEmployeeData(id: number) {
    this.hrService.getEmployeeById(id).subscribe({
      next: (res: any) => {
        this.employeeData = res.result;
        this.employeeId = this.employeeData.id;
        console.log('Value', this.employeeForm.value);
        console.log('Load', this.employeeForm.valid);
        console.log('Date', this.employeeData);
        this.employeeForm.patchValue({
          fullName: this.employeeData.fullName,
          nationalId: this.employeeData.nationalId,
          gender: this.employeeData.gender,
          type: this.employeeData.type ?? '',
          maritalStatus: this.employeeData.maritalStatus,
          birthDate: this.employeeData.birthDate,
          //
          phoneNumber: this.employeeData.phoneNumber,
          email: this.employeeData.email,
          address: this.employeeData.address,
          //
          branchId: this.employeeData.branchId,
          hireDate: this.employeeData.hireDate,
          JobDepartmentId: this.employeeData.jobDepartmentId,
          Role: this.employeeData.Role,
          JobType: this.employeeData.JobType,
          //
          basicSalary: this.employeeData.basicSalary ?? 0,
          tax: this.employeeData.tax ?? 0,
          insurance: this.employeeData.insurance ?? 0,
          allowances: this.employeeData.allowances ?? 0,
          annualDays: this.employeeData.annualDays ?? 0,
          //
          status: this.employeeData.status,
          notes: this.employeeData.notes,
          //
          isAuthorized: this.employeeData.isAuthorized ?? null,
          userName: this.employeeData.userName ?? '',
          password: '',
        });
        console.log(this.employeeForm);
        for (const key in this.employeeForm.controls) {
          const control = this.employeeForm.get(key);
          if (control?.invalid) {
            console.log(`${key} => invalid`, control.errors, control.value);
          }
        }
      },
      error: (err) => {
        console.error(err);
        this.messageService.add({
          severity: 'error',
          summary: 'خطأ',
          detail: 'فشل في تحميل بيانات الموظف',
        });
      },
    });
  }
  onDepartmentChange(deptId: number) {
    if (!this.jobTitles) {
      this.filteredJobTitles = [];
      this.employeeForm.get('JobTitleId')?.disable();
      return;
    }
    this.filteredJobTitles = this.jobTitles.filter(
      (x: any) => x.jobDepartmentId === deptId,
    );

    if (this.filteredJobTitles.length > 0) {
      this.employeeForm.get('JobTitleId')?.enable();
    } else {
      this.employeeForm.get('JobTitleId')?.disable();
    }
  }
}
