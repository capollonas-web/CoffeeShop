import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { CoffeeOrdersService } from '../../services/coffee-orders.service';
import { Order } from '../../models/order';

@Component({
  selector: 'app-orders-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './orders-list.component.html',
  styleUrls: ['./orders-list.component.scss']
})
export class OrdersListComponent implements OnInit {
  private svc = inject(CoffeeOrdersService);
  private router = inject(Router);

  orders: Order[] = [];
  loading = false;
  error: string | null = null;

  selected = new Set<string>();

  ngOnInit(): void {
    this.refresh();
  }

  refresh() {
    this.loading = true;
    this.error = null;
    this.svc.getAll().subscribe({
      next: (data) => {
        this.orders = (data || []).sort((a, b) => (a.createdAt < b.createdAt ? 1 : -1));
        this.selected.forEach(id => {
          if (!this.orders.some(o => o.id === id)) this.selected.delete(id);
        });
        this.loading = false;
      },
      error: (err) => {
        this.error = err?.message || 'Failed to load orders';
        this.loading = false;
      }
    });
  }

  friendlyStatus(s: Order['status']): string {
    const map: Record<string, string> = { Running: 'InProgress', Completed: 'Ready' } as const;
    return (map as any)[s] || s;
  }

  // NEW: safe parse & coffee type extractor
  payloadOf(o: Order): any | null {
  if (!o?.payloadJson) return null;
  try { 
    return JSON.parse(o.payloadJson); 
  } catch { 
    return null; 
  }
}

coffeeTypeOf(o: Order): string {
  const p = this.payloadOf(o);
  // Support PascalCase (CoffeeType) and camelCase (coffeeType)
  return p?.coffeeType ?? p?.CoffeeType ?? '-';
}

  // selection helpers (unchanged)
  isSelected(id: string) { return this.selected.has(id); }
  toggle(id: string, event?: Event) {
    event?.stopPropagation();
    if (this.selected.has(id)) this.selected.delete(id);
    else this.selected.add(id);
  }
  clearSelection() { this.selected.clear(); }
  allSelectableIds(): string[] { return this.orders.map(o => o.id); }
  isAllSelected(): boolean {
    const ids = this.allSelectableIds();
    return ids.length > 0 && ids.every(id => this.selected.has(id));
  }
  toggleAll(event: Event) {
    const checked = (event.target as HTMLInputElement).checked;
    const ids = this.allSelectableIds();
    if (checked) ids.forEach(id => this.selected.add(id));
    else ids.forEach(id => this.selected.delete(id));
  }
  async copySelectedIds() {
    const ids = Array.from(this.selected);
    await navigator.clipboard.writeText(ids.join('\n'));
    alert(`Copied ${ids.length} id(s) to clipboard`);
  }
  onRowClick(id: string) { this.toggle(id); }
  viewFirstSelected() {
    const first = Array.from(this.selected)[0];
    if (first) this.router.navigate(['/orders', first]);
  }
}