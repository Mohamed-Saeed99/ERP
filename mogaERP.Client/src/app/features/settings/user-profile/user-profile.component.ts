import { Component } from '@angular/core';
import { HrService } from '../../../core/services/hr.service';
import { environment } from '../../../../env/environment';
import Swal from 'sweetalert2';
import { AuthService } from '../../../auth/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-user-profile',
  templateUrl: './user-profile.component.html',
  styleUrl: './user-profile.component.css',
})
export class UserProfileComponent {
  userId!: string;
  userData!: any;
  constructor(
    private hrService: HrService,
    private authService: AuthService,
    private router: Router,
  ) {
    this.userId = sessionStorage.getItem('userId')!;
  }
  ngOnInit(): void {
    const savedTheme = localStorage.getItem('theme');
    const toggle = document.getElementById('themeToggle') as HTMLInputElement;

    if (savedTheme === 'dark') {
      document.body.classList.add('dark-theme');
      toggle.checked = true;
    }
    this.getUserData();
  }
  getUserData() {
    this.hrService.getEmployeeDataByUserId(this.userId).subscribe({
      next: (res: any) => {
        this.userData = res.result;
        console.log(this.userData);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
  getImageUrl(imagePath: string): string {
    return `${environment.baseUrlForMedia}/${imagePath}`;
  }

  getGender(gender: string) {
    if (gender === 'Male') {
      return 'ذكر';
    } else {
      return 'انثى';
    }
  }
  toggleDarkMode() {
    const body = document.body;
    body.classList.toggle('dark-theme');
    const isDark = body.classList.contains('dark-theme');
    localStorage.setItem('theme', isDark ? 'dark' : 'light');
  }

  logout() {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#3D5DA7',
      cancelButtonColor: '#ED3B93',
      confirmButtonText: 'نعم',
      cancelButtonText: 'لا',
    }).then((result) => {
      if (result.isConfirmed) {
        this.authService.logout();
        this.router.navigate(['/login']);
      }
    });
  }
}
