import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { CustomersComponent } from './customers/customers.component';
import { ProvidersComponent } from './providers/providers.component';
import { ItemsGroupsComponent } from './stores-settings/items-groups/items-groups.component';
import { MainGroupsComponent } from './stores-settings/main-groups/main-groups.component';
import { ItemsComponent } from './stores-settings/items/items.component';
import { ItemUnitsComponent } from './stores-settings/item-units/item-units.component';
import { StoresComponent } from './stores-settings/stores/stores.component';
import { StoresTypesComponent } from './stores-settings/stores-types/stores-types.component';
import { FinTreeComponent } from './finance-settings/fin-tree/fin-tree.component';
import { FinYearComponent } from './finance-settings/fin-year/fin-year.component';
import { AccountingGuideComponent } from './finance-settings/accounting-guide/accounting-guide.component';
import { TreasuriesComponent } from './finance-settings/treasuries/treasuries.component';
import { BanksComponent } from './finance-settings/banks/banks.component';
import { CostCenterComponent } from './finance-settings/cost-center/cost-center.component';
import { AccountTypesComponent } from './finance-settings/account-types/account-types.component';
import { EntriesTypesComponent } from './finance-settings/entries-types/entries-types.component';
import { TaxesComponent } from './finance-settings/taxes/taxes.component';
import { SettingsMainComponent } from '../settings/settings-main/settings-main.component';
import { PermissionsComponent } from '../settings/permissions/permissions.component';
import { BasicDataComponent } from '../settings/basic-data/basic-data.component';

const routes: Routes = [
  { path: '', component: SettingsMainComponent },
  { path: 'customers', component: CustomersComponent },
  { path: 'providers', component: ProvidersComponent },
  // Stores settings
  { path: 'stores-settings/main-groups', component: MainGroupsComponent },
  { path: 'stores-settings/items-groups', component: ItemsGroupsComponent },
  { path: 'stores-settings/item-units', component: ItemUnitsComponent },
  { path: 'stores-settings/items', component: ItemsComponent },
  { path: 'stores-settings/stores', component: StoresComponent },
  { path: 'stores-settings/stores-types', component: StoresTypesComponent },
  // Financial settings
  { path: 'finance-settings/financial-tree', component: FinTreeComponent },
  {
    path: 'finance-settings/accounting-guide',
    component: AccountingGuideComponent,
  },
  { path: 'finance-settings/account-types', component: AccountTypesComponent },
  { path: 'finance-settings/treasuries', component: TreasuriesComponent },
  { path: 'finance-settings/banks', component: BanksComponent },
  { path: 'finance-settings/financial-year', component: FinYearComponent },
  { path: 'finance-settings/cost-center', component: CostCenterComponent },
  { path: 'finance-settings/entries-types', component: EntriesTypesComponent },
  { path: 'finance-settings/taxes', component: TaxesComponent },
  { path: 'finance-settings/financial-year', component: FinYearComponent },
  { path: 'permissions', component: PermissionsComponent },
  { path: 'basic-data', component: BasicDataComponent },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class SystemSettingsRoutingModule {}
