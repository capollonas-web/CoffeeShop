
import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CoffeeOrdersService } from '../../services/coffee-orders.service';
import { Order } from '../../models/order';
import { interval, Subscription, switchMap } from 'rxjs';

@Component({
  selector: 'app-order-status',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './order-status.component.html',
  styleUrls: ['./order-status.component.scss']
})
export class OrderStatusComponent implements OnInit, OnDestroy {
  private route = inject(ActivatedRoute);
  private svc = inject(CoffeeOrdersService);

  order: Order | null = null;
  error: string | null = null;
  sub?: Subscription;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.load(id);
    this.sub = interval(2000)
      .pipe(switchMap(() => this.svc.getById(id)))
      .subscribe({ next: (o) => (this.order = o), error: () => {} });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  private load(id: string) {
    this.svc.getById(id).subscribe({
      next: (o) => (this.order = o),
      error: (err) => (this.error = err?.message || 'Failed to load order')
    });
  }

  friendlyStatus(s: Order['status']): string {
    const map: Record<string, string> = { Running: 'InProgress', Completed: 'Ready' } as const;
    return (map as any)[s] || s;
  }

  isTerminal(): boolean {
    const s = this.friendlyStatus((this.order?.status as any));
    return s === 'Ready' || s === 'Failed' || s === 'Completed';
  }

  payload(): any | null {
    if (!this.order?.payloadJson) return null;
    try { return JSON.parse(this.order.payloadJson); } catch { return null; }
  }
}
