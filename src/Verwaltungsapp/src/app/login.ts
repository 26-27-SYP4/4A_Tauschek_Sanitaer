import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';

const invalidCredentials = 'E-Mail-Adresse oder Passwort ist falsch.';

function loginErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    if (error.status === 401) return invalidCredentials;
    if (error.status === 0) {
      return 'Keine Verbindung zum Server. Prüfe deine Internetverbindung und versuche es erneut.';
    }
    if (error.status >= 500) {
      return 'Der Anmeldedienst ist derzeit nicht verfügbar. Versuche es später erneut.';
    }
  }
  return 'Anmeldung derzeit nicht möglich. Bitte versuche es erneut.';
}

@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
})
export class Login {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  protected email = '';
  protected visible = false;
  protected readonly pending = signal(false);
  protected readonly error = signal('');

  private loginTarget(): string {
    // Nur das interne Ziel aus dem Guard übernehmen, keine URL aus der Adresszeile.
    const target = this.router.lastSuccessfulNavigation()?.extras.state?.['returnUrl'];
    if (typeof target === 'string' && target.startsWith('/') && !target.startsWith('//') && !target.includes('\\')) {
      return target;
    }
    return '/verwaltung';
  }

  protected async submit(form: NgForm): Promise<void> {
    if (form.invalid || this.pending()) return;
    const password = form.controls['password'];
    this.visible = false;
    this.pending.set(true);
    this.error.set('');
    try {
      const signedIn = await this.auth.login(this.email, password.value);
      if (!signedIn) {
        this.error.set(invalidCredentials);
        return;
      }
    } catch (error) {
      this.error.set(loginErrorMessage(error));
      return;
    } finally {
      password.reset('');
      this.pending.set(false);
    }
    await this.router.navigateByUrl(this.loginTarget(), { replaceUrl: true });
  }
}
