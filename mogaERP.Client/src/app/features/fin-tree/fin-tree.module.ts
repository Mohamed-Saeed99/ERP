import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { FinTreeRoutingModule } from './fin-tree-routing.module';
import { AdditionNotificationsComponent } from './bank-actions/addition-notifications/addition-notifications.component';
import { DebitNotificationsComponent } from './bank-actions/debit-notifications/debit-notifications.component';
import { SharedModule } from '../../shared/shared.module';
import { EntriesComponent } from './entries/entries.component';
import { TableUtilityComponent } from '../../shared/table-utility/table-utility.component';
import { TreasuryComponent } from './treasury/treasury.component';
import { SalariesComponent } from './salaries/salaries.component';
import { SupplyReceiptComponent } from './supply-receipt/supply-receipt.component';
import { ExchangePermissionComponent } from './exchange-permission/exchange-permission.component';
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";
import { NgbCollapseModule } from "@ng-bootstrap/ng-bootstrap";
import { FinanceMainComponent } from './finance-main/finance-main.component';


@NgModule({
  declarations: [
    AdditionNotificationsComponent,
    DebitNotificationsComponent,
    EntriesComponent,
    TreasuryComponent,
    SalariesComponent,
    SupplyReceiptComponent,
    ExchangePermissionComponent,
    FinanceMainComponent
  ],
  imports: [
    CommonModule,
    FinTreeRoutingModule,
    SharedModule,
    TableUtilityComponent,
    TableFilterComponent,
    NgbCollapseModule
  ]
})
export class FinTreeModule { }
