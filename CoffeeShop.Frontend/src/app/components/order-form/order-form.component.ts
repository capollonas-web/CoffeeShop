import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, ValidatorFn, AbstractControl } from '@angular/forms';
import { Router } from '@angular/router';
import { CoffeeOrdersService } from '../../services/coffee-orders.service';

function oneOf(options: readonly string[]): ValidatorFn {
  return (ctrl: AbstractControl) => {
    const v = ctrl.value;
    return options.includes(v) ? null : { oneOf: { allowed: options, actual: v } };
  };
}

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './order-form.component.html',
  styleUrls: ['./order-form.component.scss']
})
export class OrderFormComponent {
  private fb = inject(FormBuilder);
  private svc = inject(CoffeeOrdersService);
  private router = inject(Router);

  // Allowed values (exactly as you specified)
  readonly validSizes = ['Small', 'Medium', 'Large'] as const;
  readonly validCoffeeTypes = ['Latte', 'Espresso', 'Cappuccino'] as const;
  readonly validMilkTypes = ['Whole', 'Skim', 'Oat', 'Almond', 'Soy', 'None'] as const;
  readonly validTemperatures = ['Hot', 'Iced'] as const;

  form = this.fb.group({
    size: ['Medium', [Validators.required, oneOf(this.validSizes)]],
    coffeeType: ['Latte', [Validators.required, oneOf(this.validCoffeeTypes)]],
    milkType: ['Almond', [Validators.required, oneOf(this.validMilkTypes)]],
    sugarCount: [1, [Validators.required, Validators.min(0)]],
    extraShot: [true, Validators.required],
    temperature: ['Hot', [Validators.required, oneOf(this.validTemperatures)]],
    notes: ['']
  });

  submitting = false;
  error: string | null = null;

  submit() {
    if (this.form.invalid) return;
    this.submitting = true;
    this.error = null;
    const payload = this.form.getRawValue();

    this.svc.create(payload).subscribe({
      next: (order) => {
        this.submitting = false;
        this.router.navigate(['/orders', order.id]);
      },
      error: (err) => {
        this.error = err?.message || 'Failed to submit order';
        this.submitting = false;
      }
    });
  }
}