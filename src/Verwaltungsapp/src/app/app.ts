import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  protected readonly signingOut = signal(false);
  protected readonly logoutFailed = signal(false);

  protected async logout(): Promise<void> {
    if (this.signingOut()) return;
    this.signingOut.set(true);
    this.logoutFailed.set(false);
    try {
      await this.auth.logout();
    } catch {
      // Die lokale Sitzung wurde bereits vor der Serveranfrage beendet.
      this.logoutFailed.set(true);
    }
    try {
      await this.router.navigateByUrl('/login', { replaceUrl: true });
    } finally {
      this.signingOut.set(false);
    }
  }
}
