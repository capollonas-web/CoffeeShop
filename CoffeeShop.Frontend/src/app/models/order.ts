
export type OrderStatus =
  | 'Pending'
  | 'InProgress'
  | 'Ready'
  | 'Failed'
  | 'Running'
  | 'Completed';

export interface CoffeePayload {
  size: 'Small' | 'Medium' | 'Large';
  coffeeType: string;
  milkType: 'Whole' | 'Skim' | 'Oat' | 'Almond' | 'Soy' | 'None';
  sugarCount: number;
  extraShot: boolean;
  temperature: 'Hot' | 'Iced';
  notes?: string;
}

export interface Order {
  id: string;
  payloadJson: string;
  status: OrderStatus;
  retryCount: number;
  createdAt: string;
  completedAt?: string | null;
  failureReason?: string | null;
}
