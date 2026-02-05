import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { LeadsComponent } from './leads/leads.component';
import { MeetingsComponent } from './activities/meetings/meetings.component';
import { CallsComponent } from './activities/calls/calls.component';
import { FollowUpComponent } from './activities/follow-up/follow-up.component';
import { CrmMainComponent } from './crm-main/crm-main.component';
const routes: Routes = [
  {
    path: '',
    component: CrmMainComponent,
  },
  {
    path: 'leads',
    component: LeadsComponent,
  },
  {
    path: 'activities/meetings',
    component: MeetingsComponent,
  },
  {
    path: 'activities/calls',
    component: CallsComponent,
  },
  {
    path: 'activities/follow-up',
    component: FollowUpComponent,
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class CrmRoutingModule {}
