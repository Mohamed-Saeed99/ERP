import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { ManufacturingRoutingModule } from './manufacturing-routing.module';
import { SetupComponent } from './setup/setup.component';
import { ProductionOrderComponent } from './production-order/production-order.component';
import { SharedModule } from '../../shared/shared.module';
import { TableUtilityComponent } from '../../shared/table-utility/table-utility.component';
import { ManufacturingOperationsComponent } from './manufacturing-operations/manufacturing-operations.component';
import { ManufacturingMainComponent } from './manufacturing-main/manufacturing-main.component';

@NgModule({
  declarations: [SetupComponent, ProductionOrderComponent, ManufacturingOperationsComponent, ManufacturingMainComponent],
  imports: [
    CommonModule,
    ManufacturingRoutingModule,
    SharedModule,
    TableUtilityComponent,
  ],
})
export class ManufacturingModule {}
