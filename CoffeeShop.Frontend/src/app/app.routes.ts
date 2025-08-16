
import { Routes } from '@angular/router';
import { OrdersListComponent } from './components/orders-list/orders-list.component';
import { OrderFormComponent } from './components/order-form/order-form.component';
import { OrderStatusComponent } from './components/order-status/order-status.component';

export const routes: Routes = [
  { path: '', component: OrdersListComponent },
  { path: 'new', component: OrderFormComponent },
  { path: 'orders/:id', component: OrderStatusComponent },
  { path: '**', redirectTo: '' }
];
