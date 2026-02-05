import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AdditionNotificationsComponent } from './bank-actions/addition-notifications/addition-notifications.component';
import { DebitNotificationsComponent } from './bank-actions/debit-notifications/debit-notifications.component';
import { EntriesComponent } from './entries/entries.component';
import { TreasuryComponent } from './treasury/treasury.component';
import { SalariesComponent } from './salaries/salaries.component';
import { SupplyReceiptComponent } from './supply-receipt/supply-receipt.component';
import { ExchangePermissionComponent } from './exchange-permission/exchange-permission.component';
import { FinanceMainComponent } from './finance-main/finance-main.component';

const routes: Routes = [
  { path: '', component: FinanceMainComponent },
  {
    path: 'bank-actions/addition-notifications',
    component: AdditionNotificationsComponent,
  },
  {
    path: 'bank-actions/debit-notifications',
    component: DebitNotificationsComponent,
  },
  { path: 'daily-entries', component: EntriesComponent },
  { path: 'salaries', component: SalariesComponent },
  { path: 'treasury', component: TreasuryComponent },
  { path: 'treasury/supply-receipt', component: SupplyReceiptComponent },
  {
    path: 'treasury/exchange-permission',
    component: ExchangePermissionComponent,
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class FinTreeRoutingModule {}
