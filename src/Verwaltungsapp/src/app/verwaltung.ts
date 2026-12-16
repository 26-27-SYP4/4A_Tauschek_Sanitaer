import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-verwaltung',
  imports: [RouterLink],
  template: `
    <section>
      <small>Lokale Demo · {{ auth.user()?.role }}</small>
      <h1>Fragen und Regeln</h1>
      @if (edit) {
        <p>Du darfst Entwürfe bearbeiten und veröffentlichen. Der Editor ist noch nicht angebunden.</p>
        <a routerLink="/verwaltung">Zurück zur Übersicht</a>
      } @else {
        <p>Der Fragenkatalog ist noch nicht angebunden.</p>
        @if (auth.canEditCatalog()) {
          <a routerLink="/fragen/bearbeiten">Zur Bearbeitungsansicht</a>
        } @else {
          <p>Du hast Lesezugriff.</p>
        }
      }
      <button class="primary" (click)="logout()">Abmelden</button>
    </section>
  `,
})
export class Verwaltung {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  protected readonly edit = inject(ActivatedRoute).snapshot.data['edit'] === true;

  protected logout(): void {
    this.auth.logout();
    void this.router.navigateByUrl('/login', { replaceUrl: true });
  }
}
