import { Injectable, isDevMode } from '@angular/core';

export interface Account {
  readonly email: string;
  readonly role: 'Mitarbeiter' | 'Geschäftsführer' | 'Administrator';
}

export abstract class AuthProvider {
  readonly available: boolean = true;
  readonly demo: { code: string; accounts: readonly Account[] } | null = null;
  abstract login(email: string, password: string): Promise<Account | null>;
  abstract logout(): Promise<void>;
}

@Injectable()
export class DemoAuthProvider extends AuthProvider {
  override readonly demo = isDevMode() ? {
    code: crypto.getRandomValues(new Uint32Array(1))[0].toString().slice(-6).padStart(6, '0'),
    accounts: [
      { role: 'Mitarbeiter', email: 'team@example.invalid' },
      { role: 'Geschäftsführer', email: 'gf@example.invalid' },
      { role: 'Administrator', email: 'admin@example.invalid' },
    ] as const,
  } : null;

  override readonly available = !!this.demo;

  async login(email: string, password: string): Promise<Account | null> {
    if (!this.demo || password !== this.demo.code) return null;
    return this.demo.accounts.find(a => a.email === email.trim().toLowerCase()) ?? null;
  }

  async logout(): Promise<void> {
    // Die Demo hält ausschließlich die lokale Sitzung im AuthService.
  }
}
