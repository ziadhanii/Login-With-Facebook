import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  isLoading = false;
  errorMessage = '';

  constructor(private authService: AuthService, private router: Router) {}

  loginWithFacebook(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.authService.loginWithFacebook().subscribe({
      next: () => {
        this.router.navigate(['/home']);
      },
      error: (err: Error) => {
        this.errorMessage = err.message;
        this.isLoading = false;
      }
    });
  }
}
