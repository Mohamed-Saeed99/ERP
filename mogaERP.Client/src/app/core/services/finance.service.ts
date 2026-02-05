import { Injectable, signal } from '@angular/core';
import { environment } from '../../../env/environment';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { debitNotification } from '../models/fin-tree/banks/debit';
import { catchError, Observable, of } from 'rxjs';
import { DailyEntry } from '../models/fin-tree/entries';
import { Banks } from '../models/system-settings/banks';
@Injectable({
  providedIn: 'root',
})
export class FinanceService {
  private baseUrl = `${environment.baseUrl}`;
  loading = signal<boolean>(false);
  error = signal<string | null>(null);

  // ======== Signals Usage ========
  debitNotifications = signal<debitNotification[]>([]);
  additionNotifications = signal<any[]>([]);
  banks = signal<Banks[]>([]);
  accounts = signal<any[]>([]);
  accountingGuidance = signal<any[]>([]);
  accountTypes = signal<any[]>([]);
  costCenters = signal<any[]>([]);
  dailyEntries = signal<DailyEntry[]>([]);
  supplyReceipts = signal<any[]>([]);
  exchangePermissions = signal<any[]>([]);
  constructor(private http: HttpClient) {}

  // ============================================== Banks ==============================================
  getAllBanks(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<any> {
    this.loading.set(true);
    const url = `${this.baseUrl}Banks?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;

    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching banks', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getBankById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Banks/${id}`);
  }
  addBank(bank: any) {
    return this.http.post<any>(`${this.baseUrl}Banks`, bank);
  }
  updateBank(id: number, bank: any) {
    return this.http.put<any>(`${this.baseUrl}Banks/${id}`, bank);
  }
  deleteBank(id: number) {
    return this.http.delete<any>(`${this.baseUrl}Banks/${id}`);
  }
  // ============================================== Accounts ==============================================
  getAllAccounts(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}Accounting/AccountTree`);
  }
  GetAccountTreeHierarchicalData(SearchText: string) {
    return this.http.get<any>(
      this.baseUrl +
        'Accounting/AccountTree/Hierarchical?SearchText=' +
        SearchText,
    );
  }
  getAccountById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Accounting/AccountTree/${id}`);
  }
  addAccount(account: any) {
    return this.http.post<any>(
      `${this.baseUrl}Accounting/AccountTree/Add`,
      account,
    );
  }
  importAccounts(file: File) {
    const formData = new FormData();
    formData.append('File', file);
    return this.http.post<any>(`${this.baseUrl}Accounting/import`, formData);
  }

  updateAccount(id: number, account: any) {
    return this.http.put<any>(
      `${this.baseUrl}Accounting/AccountTree/Update/${id}`,
      account,
    );
  }
  deleteAccount(id: number) {
    return this.http.delete<any>(
      `${this.baseUrl}Accounting/AccountTree/Delete/${id}`,
    );
  }
  // ============================================== Account Types ==============================================
  getAllAccountTypes(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<any> {
    this.loading.set(true);
    const url = `${this.baseUrl}Accounting/AccountType?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;

    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching AccountingGuidance', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getAccountTypeById(id: number) {
    return this.http.get<any>(`${this.baseUrl}Accounting/AccountType/${id}`);
  }
  addAccountType(accountType: any) {
    return this.http.post<any>(
      `${this.baseUrl}Accounting/AccountType/Add`,
      accountType,
    );
  }
  updateAccountType(id: number, accountType: any) {
    return this.http.put<any>(
      `${this.baseUrl}Accounting/AccountType/Update/${id}`,
      accountType,
    );
  }
  deleteAccountType(id: number) {
    return this.http.delete<any>(
      `${this.baseUrl}Accounting/AccountType/Delete/${id}`,
    );
  }

  // ============================================== Cost Centers ==============================================
  getAllCostCenters(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}CostCenterTree`);
  }
  getCostCenterById(id: number) {
    return this.http.get<any>(`${this.baseUrl}CostCenterTree/${id}`);
  }
  GetCostCenterTreeHierarchicalData(SearchText: string) {
    return this.http.get<any>(
      this.baseUrl +
        'CostCenterTree/GetCostCenterTreeHierarchicalData?SearchText=' +
        SearchText,
    );
  }
  addCostCenter(costCenter: any) {
    return this.http.post<any>(`${this.baseUrl}CostCenterTree`, costCenter);
  }
  updateCostCenter(id: number, costCenter: any) {
    return this.http.put<any>(
      `${this.baseUrl}CostCenterTree/${id}`,
      costCenter,
    );
  }
  deleteCostCenter(id: number) {
    return this.http.delete<any>(`${this.baseUrl}CostCenterTree/${id}`);
  }
  // ============================================== Debit Notifications ==============================================
  getDebitNotifications(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<any> {
    this.loading.set(true);
    const url = `${this.baseUrl}DebitNotification?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;

    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching debit notifications', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getDebitNotificationById(id: number) {
    return this.http.get<debitNotification>(
      `${this.baseUrl}DebitNotification/${id}`,
    );
  }
  addDebitNotification(debitNotification: debitNotification) {
    return this.http.post<debitNotification>(
      `${this.baseUrl}DebitNotification`,
      debitNotification,
    );
  }
  updateDebitNotification(id: number, debitNotification: debitNotification) {
    return this.http.put<debitNotification>(
      `${this.baseUrl}DebitNotification/${id}`,
      debitNotification,
    );
  }
  deleteDebitNotification(id: number) {
    return this.http.delete<debitNotification>(
      `${this.baseUrl}DebitNotification/${id}`,
    );
  }
  // ============================================== Addition Notifications ==============================================
  getAdditionNotifications(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<any> {
    this.loading.set(true);
    const url = `${this.baseUrl}AdditionNotifications?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;

    return this.http.get<any>(url).pipe(
      catchError((err) => {
        console.error('Error fetching addition notifications', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getAdditionNotificationById(id: number) {
    return this.http.get<any>(`${this.baseUrl}AdditionNotifications/${id}`);
  }
  addAdditionNotification(additionNotification: any) {
    return this.http.post<any>(
      `${this.baseUrl}AdditionNotifications`,
      additionNotification,
    );
  }
  updateAdditionNotification(id: number, additionNotification: any) {
    return this.http.put<any>(
      `${this.baseUrl}AdditionNotifications/${id}`,
      additionNotification,
    );
  }
  deleteAdditionNotification(id: number) {
    return this.http.delete<any>(`${this.baseUrl}AdditionNotifications/${id}`);
  }
  // ============================================== Daily Entries ==============================================
  getDailyEntries(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortBy: string = 'Id',
    sortDescending: boolean = true,
  ): Observable<{ data: DailyEntry[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}DailyRestrictions?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortBy=${sortBy}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: DailyEntry[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching daily entries', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getDailyEntryById(id: number) {
    return this.http.get<DailyEntry>(`${this.baseUrl}DailyRestrictions/${id}`);
  }
  getEntryTypes() {
    return this.http.get<any>(`${this.baseUrl}RestrictionTypes`);
  }
  addDailyEntry(dailyEntry: DailyEntry) {
    return this.http.post<DailyEntry>(
      `${this.baseUrl}DailyRestrictions`,
      dailyEntry,
    );
  }
  updateDailyEntry(id: number, dailyEntry: DailyEntry) {
    return this.http.put<DailyEntry>(
      `${this.baseUrl}DailyRestrictions/${id}`,
      dailyEntry,
    );
  }
  deleteDailyEntry(id: number) {
    return this.http.delete<DailyEntry>(
      `${this.baseUrl}DailyRestrictions/${id}`,
    );
  }

  postDailyEntry(id: number) {
    return this.http
      .post<{
        isSuccess: boolean;
        message: string;
        data?: string;
      }>(`${this.baseUrl}DailyRestrictions/${id}/post`, {})
      .pipe(
        catchError((err) => {
          console.error('Error posting daily entry', err);
          return of({ isSuccess: false, message: 'فشل ترحيل القيد' });
        }),
      );
  }

  //
  getTreasuries(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: any[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}Treasuries?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: any[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching treasuries', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getEnabledTreasuries() {
    return this.http.get<any>(this.baseUrl + 'Treasuries/Movement/Enabled');
  }
  enableTreasury(id: number) {
    return this.http.put<any>(
      this.baseUrl + `Treasuries/Movement/${id}/Re-Enable`,
      {},
    );
  }
  reDesaibleTreasury(id: number) {
    return this.http.put<any>(
      this.baseUrl + `Treasuries/Movement/${id}/Re-Disable`,
      {},
    );
  }
  getDisabledTreasuries() {
    return this.http.get<any>(this.baseUrl + 'Treasuries/Movement/Disabled');
  }
  disableTreasury(id: number, closeInDate: any) {
    return this.http.put<any>(
      this.baseUrl +
        `Treasuries/Movement/${id}/Disable?closeInDate=${closeInDate}`,
      {},
    );
  }
  getTreasuriesMovements() {
    return this.http.get<any>(this.baseUrl + 'Treasuries/all-movements');
  }
  getTreasuryMovementById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Treasuries/movement/' + id);
  }
  getTreasuriesById(id: number) {
    return this.http.get<any>(this.baseUrl + 'Treasuries/' + id);
  }
  getTransactionsForTreasury(id: any) {
    return this.http.get<any>(this.baseUrl + 'Treasuries/transactions/' + id);
  }
  addTreasury(treasury: any) {
    return this.http.post<any>(this.baseUrl + 'Treasuries', treasury);
  }
  updateTreasury(id: number, treasury: any) {
    return this.http.put<any>(this.baseUrl + 'Treasuries/' + id, treasury);
  }
  deleteTreasury(id: number) {
    return this.http.delete<any>(this.baseUrl + 'Treasuries/' + id);
  }

  //
  getSupplyReceipts(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: any[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}SupplyReceipts?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: any[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching supply receipts', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getSupplyReceiptById(id: number) {
    return this.http.get<any>(this.baseUrl + 'SupplyReceipts/' + id);
  }
  addSupplyReceipt(supplyReceipt: any) {
    return this.http.post<any>(this.baseUrl + 'SupplyReceipts', supplyReceipt);
  }
  updateSupplyReceipt(id: number, supplyReceipt: any) {
    return this.http.put<any>(
      this.baseUrl + 'SupplyReceipts/' + id,
      supplyReceipt,
    );
  }
  deleteSupplyReceipt(id: number) {
    return this.http.delete<any>(this.baseUrl + 'SupplyReceipts/' + id);
  }
  //
  getDispensePermissions(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortDescending: boolean = true,
  ): Observable<{ data: any[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}DispensePermissions?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortDescending=${sortDescending}`;
    return this.http.get<{ data: any[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching dispense permissions', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getDispensePermissionById(id: number) {
    return this.http.get<any>(this.baseUrl + 'DispensePermissions/' + id);
  }
  addDispensePermission(dispensePermission: any) {
    return this.http.post<any>(
      this.baseUrl + 'DispensePermissions',
      dispensePermission,
    );
  }
  updateDispensePermission(id: number, dispensePermission: any) {
    return this.http.put<any>(
      this.baseUrl + 'DispensePermissions/' + id,
      dispensePermission,
    );
  }
  deleteDispensePermission(id: number) {
    return this.http.delete<any>(this.baseUrl + 'DispensePermissions/' + id);
  }
  //
  getAccountingGuidance(
    pageNumber: number,
    pageSize: number,
    searchTerm: string = '',
    sortBy: string = 'Id',
    SortDescending: boolean = true,
  ): Observable<{ data: any[]; totalCount: number }> {
    this.loading.set(true);
    const url = `${this.baseUrl}AccountingGuidance?PageNumber=${pageNumber}&PageSize=${pageSize}&SearchTerm=${searchTerm}&SortBy=${sortBy}&SortDescending=${SortDescending}`;
    return this.http.get<{ data: any[]; totalCount: number }>(url).pipe(
      catchError((err) => {
        console.error('Error fetching accounting guidance', err);
        return of({ data: [], totalCount: 0 });
      }),
    );
  }
  getAccountingGuidanceById(id: number) {
    return this.http.get<any>(this.baseUrl + 'AccountingGuidance/' + id);
  }
  addAccountingGuidance(accountingGuidance: any) {
    return this.http.post<any>(
      this.baseUrl + 'AccountingGuidance',
      accountingGuidance,
    );
  }
  updateAccountingGuidance(id: number, accountingGuidance: any) {
    return this.http.put<any>(
      this.baseUrl + 'AccountingGuidance/' + id,
      accountingGuidance,
    );
  }
  deleteAccountingGuidance(id: number) {
    return this.http.delete<any>(this.baseUrl + 'AccountingGuidance/' + id);
  }

  // fin-year
  getFiscalYears() {
    return this.http.get<any>(this.baseUrl + 'FiscalYears');
  }
  postFiscalYear(fiscalYear: any) {
    return this.http.post<any>(this.baseUrl + 'FiscalYears', fiscalYear);
  }
  closeFiscalYear(data: any) {
    return this.http.post<any>(
      this.baseUrl + 'FiscalYears/fiscalyear/close-latest',
      data,
    );
  }
  //
  getStockSheet(id: number) {
    return this.http.get<any>(
      this.baseUrl + 'StockCount/stock-sheet?storeId=' + id,
    );
  }
  getStockCounts(pagingFilter: any) {
    const params = new HttpParams()
      .set('currentPage', pagingFilter.currentPage.toString())
      .set('pageSize', pagingFilter.pageSize.toString())
      .set('searchTerm', pagingFilter.searchText || '')
      .set('filterList', JSON.stringify(pagingFilter.filterList || []));

    return this.http.get<any>(this.baseUrl + 'StockCount', {
      params,
    });
  }
  getStockCountById(id: number) {
    return this.http.get<any>(this.baseUrl + 'StockCount/' + id);
  }
  addCountingStock(stockCount: any) {
    return this.http.post<any>(this.baseUrl + 'StockCount/execute', stockCount);
  }
}
