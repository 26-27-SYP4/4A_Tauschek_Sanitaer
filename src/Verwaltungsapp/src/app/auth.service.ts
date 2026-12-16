import { computed, inject, Injectable, signal } from '@angular/core';
import { Account, AuthProvider } from './auth.provider';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly provider = inject(AuthProvider);
  private readonly session = signal<Account | null>(null);
  readonly user = this.session.asReadonly();
  readonly demo = this.provider.demo;
  readonly available = this.provider.available;
  readonly canEditCatalog = computed(() => {
    const role = this.user()?.role;
    return role === 'Administrator' || role === 'Geschäftsführer';
  });

  async login(email: string, password: string): Promise<boolean> {
    const account = await this.provider.login(email, password);
    this.session.set(account);
    return !!account;
  }

  async logout(): Promise<void> {
    this.session.set(null);
    await this.provider.logout();
  }
}
