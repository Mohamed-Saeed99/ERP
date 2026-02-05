import { Component } from '@angular/core';
import { AuthService } from '../../../auth/auth.service';
import { trigger, transition, style, animate } from '@angular/animations';

@Component({
  selector: 'app-purchases-main',
  templateUrl: './purchases-main.component.html',
  styleUrl: './purchases-main.component.css',
  animations: [
    trigger('fadeIn', [
      transition(':enter', [
        style({ opacity: 0 }),
        animate('200ms ease-in', style({ opacity: 1 })),
      ]),
      transition(':leave', [animate('200ms ease-out', style({ opacity: 0 }))]),
    ]),
  ],
})
export class PurchasesMainComponent {
  constructor(public auth: AuthService) {}
}
