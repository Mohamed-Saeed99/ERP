import { Component } from '@angular/core';
import { trigger, transition, style, animate } from '@angular/animations';
import { AuthService } from '../../../auth/auth.service';

@Component({
  selector: 'app-sales-main',
  templateUrl: './sales-main.component.html',
  styleUrl: './sales-main.component.css',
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
export class SalesMainComponent {
  constructor(public auth: AuthService) {}
}
