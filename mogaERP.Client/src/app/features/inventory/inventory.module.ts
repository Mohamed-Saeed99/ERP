import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { InventoryRoutingModule } from './inventory-routing.module';
import { ReciptPermissionsComponent } from './recipt-permissions/recipt-permissions.component';
import { SharedModule } from '../../shared/shared.module';
import { ExchangeRequestComponent } from './exchange-request/exchange-request.component';
import { ExchangePermissionsComponent } from './exchange-permissions/exchange-permissions.component';
import { TableUtilityComponent } from "../../shared/table-utility/table-utility.component";
import { TableFilterComponent } from "../../shared/table-filter/table-filter.component";
import { InventoryMainComponent } from './inventory-main/inventory-main.component';
import { StockCountComponent } from './stock-count/stock-count.component';


@NgModule({
  declarations: [
    ReciptPermissionsComponent,
    ExchangeRequestComponent,
    ExchangePermissionsComponent,
    InventoryMainComponent,
    StockCountComponent
  ],
  imports: [
    CommonModule,
    InventoryRoutingModule,
    SharedModule,
    TableUtilityComponent,
    TableFilterComponent
]
})
export class InventoryModule { }
