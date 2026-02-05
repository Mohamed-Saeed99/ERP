import { Component } from '@angular/core';
import { AuthService } from '../../../auth/auth.service';
import { animate, style, transition, trigger } from '@angular/animations';

@Component({
  selector: 'app-crm-main',
  templateUrl: './crm-main.component.html',
  styleUrl: './crm-main.component.css',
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
export class CrmMainComponent {
  constructor(public auth: AuthService) {}
}
