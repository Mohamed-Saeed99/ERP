import { Component } from '@angular/core';
import { animate, style, transition, trigger } from '@angular/animations';
import { AuthService } from '../../../auth/auth.service';

@Component({
  selector: 'app-hr-main',
  templateUrl: './hr-main.component.html',
  styleUrl: './hr-main.component.css',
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
export class HrMainComponent {
  constructor(public auth: AuthService) {}
}
