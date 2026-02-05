import { Component } from '@angular/core';
import { trigger, transition, style, animate } from '@angular/animations';
import { AuthService } from '../../../auth/auth.service';

@Component({
  selector: 'app-manufacturing-main',
  templateUrl: './manufacturing-main.component.html',
  styleUrl: './manufacturing-main.component.css',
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
export class ManufacturingMainComponent {
  constructor(public auth: AuthService) {}
}
