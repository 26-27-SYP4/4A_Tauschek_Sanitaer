import { Component, inject } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService, demoAccounts } from './auth.service';

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
})
export class Login {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  protected readonly accounts = demoAccounts;
  protected email = '';
  protected password = '';
  protected visible = false;
  protected failed = false;

  protected submit(form: NgForm): void {
    if (form.invalid) return;
    this.failed = !this.auth.login(this.email, this.password);
    this.password = '';
    this.visible = false;
    if (!this.failed) void this.router.navigateByUrl('/verwaltung', { replaceUrl: true });
  }
}
