import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { PurchasesRoutingModule } from './purchases-routing.module';
import { PurchaseRequestComponent } from './purchase-request/purchase-request.component';
import { PurchaseOrderComponent } from './purchase-order/purchase-order.component';
import { PriceQoutationsComponent } from './price-qoutations/price-qoutations.component';
import { SharedModule } from '../../shared/shared.module';
import { FloatLabelModule } from 'primeng/floatlabel';
import { InputTextModule } from 'primeng/inputtext';
import { TableUtilityComponent } from "../../shared/table-utility/table-utility.component";
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";
import { PurchasesMainComponent } from './purchases-main/purchases-main.component';


@NgModule({
  declarations: [
    PurchaseRequestComponent,
    PurchaseOrderComponent,
    PriceQoutationsComponent,
    PurchasesMainComponent
  ],
  imports: [
    CommonModule,
    PurchasesRoutingModule,
    SharedModule,
    FloatLabelModule,
    InputTextModule,
    TableUtilityComponent,
    TableFilterComponent
]
})
export class PurchasesModule { }
