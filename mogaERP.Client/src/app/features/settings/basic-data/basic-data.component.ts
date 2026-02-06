import { Component } from '@angular/core';
import { FormGroup, FormBuilder, Validators } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { SettingsService } from '../../../core/services/settings.service';
import { SysSettingsService } from '../../../core/services/sys-settings.service';

@Component({
  selector: 'app-basic-data',
  templateUrl: './basic-data.component.html',
  styleUrl: './basic-data.component.css',
  providers: [MessageService],
})
export class BasicDataComponent {
  settingsForm!: FormGroup;
  accounts: any[] = [];
  stores: any[] = [];
  constructor(
    private fb: FormBuilder,
    private settingsService: SettingsService,
    private sysService: SysSettingsService,
    private toast: MessageService,
  ) {}

  ngOnInit(): void {
    this.initForm();
    this.loadSettings();
    this.getAccounts();
    this.getStores();
  }
  getAccounts() {
    this.settingsService.GetAccountsSelector().subscribe({
      next: (res: any) => {
        this.accounts = res.result;
        console.log('Accounts:', this.accounts);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
  }
  getStores() {
    this.sysService.getAllStores('').subscribe({
      next: (res: any) => {
        this.stores = res.result;
        console.log('Stores:', this.stores);
      },
      error: (err: any) => {
        console.log(err);
      },
    });
  }
  get f() {
    return this.settingsForm.controls;
  }

  private initForm(): void {
    this.settingsForm = this.fb.group({
      operatingExpensesAccountId: [null, Validators.required],
      wageExpensesAccountId: [null, Validators.required],
      productionStoreAccountId: [null, Validators.required],
      cogsAccountId: [null, Validators.required],

      mainStoreId: [null, Validators.required],

      inventoryGainAccountId: [null, Validators.required],
      inventoryLossAccountId: [null, Validators.required],

      suppliersAccountId: [null, Validators.required],
      clientsAccountId: [null, Validators.required],

      revenueExpenditureAccountId: [null, Validators.required],

      salesReturnAccountId: [null, Validators.required],
      cogsReturnAccountId: [null, Validators.required],
      vatReturnAccountId: [null, Validators.required],

      benchmark: [null, [Validators.required, Validators.min(1)]],
    });
  }

  private loadSettings(): void {
    this.settingsService.getBasicData().subscribe((res: any) => {
      if (res.isSuccess && res.result) {
        this.settingsForm.patchValue(res.result);
      }
    });
  }

  onSubmit(): void {
    if (this.settingsForm.invalid) return;

    this.settingsService
      .saveBasicData(this.settingsForm.value)
      .subscribe((res: any) => {
        if (res.isSuccess) {
          this.toast.add({
            severity: 'success',
            summary: 'تم الحفظ',
            detail: 'تم حفظ الإعدادات بنجاح',
          });
        } else {
          this.toast.add({
            severity: 'error',
            summary: 'خطأ',
            detail: res.message,
          });
        }
      });
  }
}
