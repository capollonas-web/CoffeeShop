import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';
import { Observable, map } from 'rxjs';
import { Order } from '../models/order';

@Injectable({ providedIn: 'root' })
export class CoffeeOrdersService {
  private http = inject(HttpClient);
  private baseUrl = environment.apiBaseUrl;            // e.g. https://localhost:55027
  private ordersBasePath = environment.ordersBasePath; // '/api/orders'

  // --- Normalizers: handle PascalCase vs camelCase and enum ints vs strings ---
  private normalizeOrder = (o: any): Order => {
    // map Status (could be string or numeric enum)
    const statusRaw = o.status ?? o.Status;
    const status =
      typeof statusRaw === 'string'
        ? statusRaw
        : this.statusFromNumber(statusRaw);

    return {
      id: o.id ?? o.Id,
      payloadJson: o.payloadJson ?? o.PayloadJson ?? '',
      status,
      retryCount: o.retryCount ?? o.RetryCount ?? 0,
      createdAt: o.createdAt ?? o.CreatedAt,
      completedAt: (o.completedAt ?? o.CompletedAt) ?? null,
      failureReason: (o.failureReason ?? o.FailureReason) ?? null
    } as Order;
  };

  private statusFromNumber(n: number | undefined): Order['status'] {
    // adjust if your enum order differs
    // e.g. 0=Pending,1=Running,2=Completed,3=Failed  OR  0=Pending,1=InProgress,2=Ready,3=Failed
    const byIndex: Order['status'][] = ['Pending', 'InProgress', 'Ready', 'Failed'];
    if (typeof n === 'number' && n >= 0 && n < byIndex.length) return byIndex[n];
    return 'Pending';
  }

  // --- API methods ---
  getAll(): Observable<Order[]> {
    return this.http
      .get<any[]>(`${this.baseUrl}${this.ordersBasePath}`)
      .pipe(map(arr => (arr || []).map(this.normalizeOrder)));
  }

  getById(id: string): Observable<Order> {
    return this.http
      .get<any>(`${this.baseUrl}${this.ordersBasePath}/${id}`)
      .pipe(map(this.normalizeOrder));
  }

  // Your controller expects RAW payload (CoffeeOrderPayload), not { payloadJson }
  create(payload: any): Observable<Order> {
    return this.http
      .post<any>(`${this.baseUrl}${this.ordersBasePath}`, payload)
      .pipe(map(this.normalizeOrder));
  }
}