import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ReciptPermissionsComponent } from './recipt-permissions/recipt-permissions.component';
import { ExchangeRequestComponent } from './exchange-request/exchange-request.component';
import { ExchangePermissionsComponent } from './exchange-permissions/exchange-permissions.component';
import { InventoryMainComponent } from './inventory-main/inventory-main.component';
import { authGuard } from '../../core/guards/auth.guard';
import { StockCountComponent } from './stock-count/stock-count.component';

const routes: Routes = [
  {
    path: '',
    component: InventoryMainComponent,
  },
  {
    path: 'recipt-permissions',
    component: ReciptPermissionsComponent,
  },
  {
    path: 'exchange-request',
    component: ExchangeRequestComponent,
  },
  {
    path: 'exchange-permissions',
    component: ExchangePermissionsComponent,
  },
  {
    path: 'stock-count',
    component: StockCountComponent,
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class InventoryRoutingModule {}
