import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { SalesRoutingModule } from './sales-routing.module';
import { QuotationsComponent } from './quotations/quotations.component';
import { ReturnsComponent } from './returns/returns.component';
import { InvoicesComponent } from './invoices/invoices.component';
import { SharedModule } from '../../shared/shared.module';
import { TableUtilityComponent } from '../../shared/table-utility/table-utility.component';
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";
import { SalesMainComponent } from './sales-main/sales-main.component';


@NgModule({
  declarations: [
    QuotationsComponent,
    ReturnsComponent,
    InvoicesComponent,
    SalesMainComponent
  ],
  imports: [
    CommonModule,
    SalesRoutingModule,
    SharedModule,
    TableUtilityComponent,
    TableFilterComponent
]
})
export class SalesModule { }
