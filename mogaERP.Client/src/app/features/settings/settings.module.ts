import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';

import { SettingsRoutingModule } from './settings-routing.module';
import { UserProfileComponent } from './user-profile/user-profile.component';
import { SharedModule } from '../../shared/shared.module';
import { PermissionsComponent } from './permissions/permissions.component';
import { SettingsMainComponent } from './settings-main/settings-main.component';
import { BasicDataComponent } from './basic-data/basic-data.component';

@NgModule({
  declarations: [UserProfileComponent, PermissionsComponent, SettingsMainComponent, BasicDataComponent],
  imports: [CommonModule, SettingsRoutingModule, SharedModule],
})
export class SettingsModule {}
