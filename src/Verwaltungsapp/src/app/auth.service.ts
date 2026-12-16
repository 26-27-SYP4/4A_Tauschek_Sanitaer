import { computed, Injectable, isDevMode, signal } from '@angular/core';

export const demoAccounts = [
  { role: 'Mitarbeiter', email: 'team@example.invalid' },
  { role: 'Geschäftsführer', email: 'gf@example.invalid' },
  { role: 'Administrator', email: 'admin@example.invalid' },
] as const;

type Account = (typeof demoAccounts)[number];

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly session = signal<Account | null>(null);
  readonly user = this.session.asReadonly();
  readonly canEditCatalog = computed(() => {
    const role = this.user()?.role;
    return role === 'Administrator' || role === 'Geschäftsführer';
  });

  // Nur eine lokale Formularsimulation. Keine Sitzung oder Zugangsdaten persistieren.
  readonly demoCode = isDevMode()
    ? crypto.getRandomValues(new Uint32Array(1))[0].toString().slice(-6).padStart(6, '0')
    : null;

  login(email: string, password: string): boolean {
    const account = demoAccounts.find(a => a.email === email.trim().toLowerCase());
    if (!account || !this.demoCode || password !== this.demoCode) return false;
    this.session.set(account);
    return true;
  }

  logout(): void {
    this.session.set(null);
  }
}
