import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, map, Observable, of } from 'rxjs';
import { signal } from '@angular/core';
import { environment } from '../../../env/environment';
import { Department } from '../models/system-settings/departments';
import { JobLevel } from '../models/hr/jobLevel';
import { JobType } from '../models/hr/JobType';
import { JobTitle } from '../models/hr/jobTitle';
import { Employee } from '../models/hr/employee';
import { Punishment } from '../models/hr/Punishment';
@Injectable({
  providedIn: 'root',
})
export class HrService {
  private baseUrl = `${environment.baseUrl}`;
  loading = signal<boolean>(false);
  error = signal<string | null>(null);
  constructor(private http: HttpClient) {}
  // ===================================================== Departments ===============================================================
  getDepartments(
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: Department[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}JobDepartments?SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: Department[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching departments', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getDepartmentById(id: number) {
    return this.http.get<Department>(`${this.baseUrl}JobDepartments/${id}`);
  }
  addDepartment(department: Department) {
    return this.http.post<Department>(
      `${this.baseUrl}JobDepartments`,
      department,
    );
  }
  updateDepartment(id: number, department: Department) {
    return this.http.put<Department>(
      `${this.baseUrl}JobDepartments/${id}`,
      department,
    );
  }
  deleteDepartment(id: number) {
    return this.http.delete<any>(`${this.baseUrl}JobDepartments/${id}`);
  }

  // ===================================================== Departments ===============================================================
  // ===================================================== Levels ===============================================================
  getLevels(
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: JobLevel[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}JobLevels?SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: JobLevel[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching levels', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getLevelById(id: number) {
    return this.http.get<JobLevel>(`${this.baseUrl}JobLevels/${id}`);
  }
  addLevel(level: JobLevel) {
    return this.http.post<JobLevel>(`${this.baseUrl}JobLevels`, level);
  }
  updateLevel(id: number, level: JobLevel) {
    return this.http.put<JobLevel>(`${this.baseUrl}JobLevels/${id}`, level);
  }
  deleteLevel(id: number) {
    return this.http.delete<JobLevel>(`${this.baseUrl}JobLevels/${id}`);
  }

  // ===================================================== Levels ===============================================================
  // ===================================================== Types ===============================================================
  getTypes(
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: JobType[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}JobTypes?SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: JobType[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching types', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getTypeById(id: number) {
    return this.http.get<JobType>(`${this.baseUrl}JobTypes/${id}`);
  }
  addType(type: JobType) {
    return this.http.post<JobType>(`${this.baseUrl}JobTypes`, type);
  }
  updateType(id: number, type: JobType) {
    return this.http.put<JobType>(`${this.baseUrl}JobTypes/${id}`, type);
  }
  deleteType(id: number) {
    return this.http.delete<JobType>(`${this.baseUrl}JobTypes/${id}`);
  }
  // ===================================================== Types ===============================================================
  // ===================================================== Titles ===============================================================
  getTitles(
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: JobTitle[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}JobTitles?SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: JobTitle[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching titles', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getTitleById(id: number) {
    return this.http.get<JobTitle>(`${this.baseUrl}JobTitles/${id}`);
  }
  addTitle(title: JobTitle) {
    return this.http.post<JobTitle>(`${this.baseUrl}JobTitles`, title);
  }
  updateTitle(id: number, title: JobTitle) {
    return this.http.put<JobTitle>(`${this.baseUrl}JobTitles/${id}`, title);
  }
  deleteTitle(id: number) {
    return this.http.delete<JobTitle>(`${this.baseUrl}JobTitles/${id}`);
  }
  // ===================================================== Jobs ===============================================================
  getEmployees(
    page: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: Employee[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}Staff?SearchTerm=${searchTerm}&SortDescending=${sortDescending}&Page=${page}&PageSize=${pageSize}`;
    return this.http.get<{ data: Employee[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching employees', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getEmployeeById(id: number) {
    return this.http.get<Employee>(`${this.baseUrl}Staff/${id}`);
  }
  getEmployeeDataByUserId(id: string) {
    return this.http.get<Employee>(`${this.baseUrl}Staff/profile/${id}`);
  }
  addEmployee(employee: FormData) {
    return this.http.post<Employee>(`${this.baseUrl}Staff`, employee);
  }
  updateEmployee(id: number, employee: FormData) {
    return this.http.put<Employee>(`${this.baseUrl}Staff/${id}`, employee);
  }
  updateInActiveEmployeeStatus(id: number, status: string) {
    return this.http.put<Employee>(`${this.baseUrl}Staff/inActive/${id}`, {
      status,
    });
  }

  getAllUsers() {
    return this.http.get<any>(`${this.baseUrl}Staff/users`);
  }

  getUserFeatures(userId: string) {
    return this.http.get<string[]>(
      `${this.baseUrl}Staff/users/${userId}/features`,
    );
  }

  addFeatures(userId: string, features: string[]) {
    return this.http.put(
      `${this.baseUrl}Staff/users/${userId}/features`,
      features,
    );
  }

  updateOnLeaveEmployeeStatus(id: number, status: string) {
    return this.http.put<Employee>(`${this.baseUrl}Staff/onLeave/${id}`, {
      status,
    });
  }

  updateSuspendedEmployeeStatus(id: number, status: string) {
    return this.http.put<Employee>(`${this.baseUrl}Staff/suspended/${id}`, {
      status,
    });
  }
  updateActiveEmployeeStatus(id: number, status: string) {
    return this.http.put<Employee>(`${this.baseUrl}Staff/active/${id}`, {
      status,
    });
  }
  deleteEmployee(id: number) {
    return this.http.delete<Employee>(`${this.baseUrl}Staff/${id}`);
  }
  // ===================================================== Vacations ===============================================================
  getAllEmployeeVacations(
    pageNumber: number,
    pageSize: number,
  ): Observable<any> {
    const url = `${this.baseUrl}Vacation/GetAllEmployeeVacationsData`;
    const body = {
      pageNumber: pageNumber,
      pageSize: pageSize,
    };
    return this.http.post<any>(url, body).pipe(
      catchError((err) => {
        console.error('Error fetching all employee vacations', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }

  getVacationsByEmployeeId(
    employeeId: number,
    pageNumber: number,
    pageSize: number,
  ): Observable<any> {
    const url = `${this.baseUrl}Vacation/GetVacationsByEmployeeId?EmployeeId=${employeeId}`;
    const body = {
      pageNumber: pageNumber,
      pageSize: pageSize,
    };
    return this.http.post<any>(url, body).pipe(
      catchError((err) => {
        console.error(
          `Error fetching vacations for employee ${employeeId}`,
          err,
        );
        return of({ data: [], totalCount: 0 });
      }),
    );
  }

  addVacation(employeeId: number, model: any): Observable<any> {
    const url = `${this.baseUrl}Vacation/AddNewEmployeeVacation?employeeId=${employeeId}`;
    return this.http.post<any>(url, model).pipe(
      catchError((err) => {
        console.error('Error adding new vacation', err);
        return of({ message: 'حدث خطأ أثناء إضافة الإجازة' });
      }),
    );
  }

  approveVacation(
    vacationId: number,
    employeeId: number,
    approveStatus: boolean,
  ): Observable<any> {
    const url = `${this.baseUrl}Vacation/ApproveEmployeeVacation?VacationId=${vacationId}&EmployeeId=${employeeId}&ApproveStatus=${approveStatus}`;
    return this.http.post<any>(url, {}).pipe(
      catchError((err) => {
        console.error('Error approving vacation', err);
        return of({ message: 'حدث خطأ أثناء اعتماد الإجازة' });
      }),
    );
  }

  deleteVacation(vacationId: number): Observable<any> {
    const url = `${this.baseUrl}Vacation/DeleteVacation?VacationId=${vacationId}`;
    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error deleting vacation', err);
        return of({ message: 'حدث خطأ أثناء حذف الإجازة' });
      }),
    );
  }

  editVacation(vacation: any): Observable<any> {
    const url = `${this.baseUrl}Vacation/EditEmployeeVacation`;
    return this.http.post<any>(url, vacation).pipe(
      catchError((err) => {
        console.error('Error editing vacation', err);
        return of({ message: 'حدث خطأ أثناء تعديل الإجازة' });
      }),
    );
  }

  getVacationTypes(): Observable<any[]> {
    const url = `${this.baseUrl}Vacation/GetVacationTypes`;
    return this.http.get<any[]>(url).pipe(
      catchError((err) => {
        console.error('Error fetching vacation types', err);
        return of([]);
      }),
    );
  }

  // ===================================================== Vacations ===============================================================

  // ===================================================== Punishments ===============================================================

  getPunishments(
    page: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<Punishment[]> {
    // بس نرجع المصفوفة مباشرة
    const url = `${this.baseUrl}Punishment?SearchTerm=${searchTerm}&SortDescending=${sortDescending}&Page=${page}&PageSize=${pageSize}`;
    return this.http
      .get<{ isSuccess: boolean; message: string; result: Punishment[] }>(url)
      .pipe(
        map((res) => res.result || []), // ناخد بس المصفوفة
        catchError((err) => {
          console.error('Error fetching punishments', err);
          return of([]);
        }),
      );
  }

  getPunishmentById(id: number) {
    return this.http.get<Punishment>(`${this.baseUrl}Punishment/${id}`);
  }

  addPunishment(punishment: any) {
    return this.http.post<Punishment>(`${this.baseUrl}Punishment`, punishment);
  }

  updatePunishment(id: number, punishment: any) {
    return this.http.put<Punishment>(
      `${this.baseUrl}Punishment/${id}`,
      punishment,
    );
  }

  deletePunishment(id: number) {
    return this.http.delete<Punishment>(`${this.baseUrl}Punishment/${id}`);
  }
  // ===================================================== Punishments ===============================================================

  // ===================================================== Import Attendance ===============================================================  // ===================================================== Import Attendance ===============================================================
  importCsv(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http
      .post(`${this.baseUrl}Attendance/import-csv`, formData)
      .pipe(
        catchError((err) => {
          console.error('Error importing CSV', err);
          return of({ message: 'حدث خطأ أثناء استيراد CSV' });
        }),
      );
  }

  importExcel(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http
      .post(`${this.baseUrl}Attendance/import-excel`, formData)
      .pipe(
        catchError((err) => {
          console.error('Error importing Excel', err);
          return of({ message: 'حدث خطأ أثناء استيراد Excel' });
        }),
      );
  }

  // ===================================================== Attendance CRUD ===============================================================
  getAttendance(params: any = {}): Observable<any> {
    return this.http.get(`${this.baseUrl}Attendance`, { params }).pipe(
      catchError((err) => {
        console.error('Error fetching attendance', err);
        return of({ result: [] });
      }),
    );
  }

  getAttendanceById(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}Attendance/${id}`).pipe(
      catchError((err) => {
        console.error(`Error fetching attendance ${id}`, err);
        return of({ message: 'حدث خطأ أثناء جلب الحضور' });
      }),
    );
  }

  addAttendance(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}Attendance`, data).pipe(
      catchError((err) => {
        console.error('Error adding attendance', err);
        return of({ message: 'حدث خطأ أثناء إضافة الحضور' });
      }),
    );
  }

  updateAttendance(id: number, data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}Attendance/${id}`, data).pipe(
      catchError((err) => {
        console.error(`Error updating attendance ${id}`, err);
        return of({ message: 'حدث خطأ أثناء تعديل الحضور' });
      }),
    );
  }

  deleteAttendance(id: number): Observable<any> {
    const url = `${this.baseUrl}Attendance/${id}`;
    return this.http.delete<any>(url).pipe(
      catchError((err) => {
        console.error(`Error deleting attendance with ID ${id}`, err);
        return of({ message: 'حدث خطأ أثناء حذف الحضور' });
      }),
    );
  }

  approveAttendance(data: any): Observable<any> {
    return this.http.put(`${this.baseUrl}Attendance/approve`, data).pipe(
      catchError((err) => {
        console.error('Error approving attendance', err);
        return of({ message: 'حدث خطأ أثناء اعتماد الحضور' });
      }),
    );
  }

  // رفع ملف Excel وعرض الـ Preview
  previewExcel(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('File', file);

    return this.http
      .post(`${this.baseUrl}Attendance/preview-excel`, formData)
      .pipe(
        catchError((err) => {
          console.error('Error previewing Excel', err);
          return of({ result: [], message: 'حدث خطأ أثناء عرض المعاينة' });
        }),
      );
  }

  // حفظ البيانات بعد المعاينة
  saveImportedAttendances(attendances: any[]): Observable<any> {
    return this.http
      .post(`${this.baseUrl}Attendance/save-imported`, attendances)
      .pipe(
        catchError((err) => {
          console.error('Error saving imported attendances', err);
          return of({ message: 'حدث خطأ أثناء حفظ بيانات الحضور' });
        }),
      );
  }

  // ===================================================== Salaries ===============================================================
  generateSalaries(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}Attendance/salaries`, data).pipe(
      catchError((err) => {
        console.error('Error generating salaries', err);
        return of({ message: 'حدث خطأ أثناء إنشاء الرواتب' });
      }),
    );
  }

  addSalary(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}Attendance/salaries/add`, data).pipe(
      catchError((err) => {
        console.error('Error adding salary', err);
        return of({ message: 'حدث خطأ أثناء إضافة الراتب' });
      }),
    );
  }
}
