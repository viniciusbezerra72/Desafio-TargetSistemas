import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import { Product, Movement, CreateMovementDto } from './models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private http = inject(HttpClient);
  private base = environment.apiBaseUrl;

  listProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.base}/Products`);
  }

  listMovements(filters: {
    productCode?: number;
    text?: string;
    dateFrom?: string;
    dateTo?: string;
  } = {}): Observable<Movement[]> {
    let params = new HttpParams();
    if (filters.productCode != null) params = params.set('productCode', filters.productCode);
    if (filters.text) params = params.set('text', filters.text);
    if (filters.dateFrom) params = params.set('dateFrom', filters.dateFrom);
    if (filters.dateTo) params = params.set('dateTo', filters.dateTo);

    return this.http.get<Movement[]>(`${this.base}/Movements`, { params });
  }

  createMovement(dto: CreateMovementDto): Observable<{ id: string }> {
    return this.http.post<{ id: string }>(`${this.base}/Movements`, dto);
  }

  reverseMovement(id: string): Observable<void> {
    return this.http.post<void>(`${this.base}/Movements/${id}/reverse`, {});
  }
}
