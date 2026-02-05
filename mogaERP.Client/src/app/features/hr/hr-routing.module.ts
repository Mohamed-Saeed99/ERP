import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { EmployeesComponent } from './employees/employees.component';
import { DepartmentsComponent } from './departments/departments.component';
import { JobLevelsComponent } from './job-levels/job-levels.component';
import { JobCategoriesComponent } from './job-categories/job-categories.component';
import { JobsComponent } from './jobs/jobs.component';
import { AddEmployeeComponent } from './add-employee/add-employee.component';
import { VacationComponent } from './vacation/vacation.component';
import { PunishmentComponent } from './punishment/punishment.component';
import { AttendanceComponent } from './attendance/attendance.component';
import { HrMainComponent } from './hr-main/hr-main.component';

const routes: Routes = [
  {
    path: '',
    component: HrMainComponent,
  },
  {
    path: 'employees',
    component: EmployeesComponent,
  },
  {
    path: 'departments',
    component: DepartmentsComponent,
  },
  // {
  //   path: 'job-levels',
  //   component: JobLevelsComponent,
  // },
  // {
  //   path: 'job-categories',
  //   component: JobCategoriesComponent,
  // },
  {
    path: 'job-management',
    component: JobsComponent,
  },
  {
    path: 'add-employee',
    component: AddEmployeeComponent,
  },
  {
    path: 'vacation',
    component: VacationComponent,
  },
  {
    path: 'punishment',
    component: PunishmentComponent,
  },
  {
    path: 'attendance',
    component: AttendanceComponent,
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule],
})
export class HrRoutingModule {}
