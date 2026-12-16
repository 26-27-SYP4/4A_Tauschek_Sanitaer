import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';
import { AuthService, demoAccounts } from './auth.service';

describe('App', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ imports: [App], providers: [provideRouter(routes)] });
  });

  async function open(path: string) {
    const fixture = TestBed.createComponent(App);
    expect(fixture.componentInstance).toBeTruthy();
    fixture.detectChanges();
    await TestBed.inject(Router).navigateByUrl(path);
    await fixture.whenStable();
    return fixture;
  }

  it('shows the login title for protected deep links', async () => {
    const fixture = await open('/fragen/bearbeiten');
    expect(TestBed.inject(Router).url).toBe('/login');
    expect(fixture.nativeElement.querySelector('h1').textContent).toContain('Anmelden');
  });

  it('rejects invalid credentials', () => {
    const auth = TestBed.inject(AuthService);
    expect(auth.login(demoAccounts[0].email, '')).toBe(false);
    expect(auth.login('unknown@example.invalid', auth.demoCode!)).toBe(false);
    expect(auth.user()).toBeNull();
  });

  for (const account of demoAccounts) {
    it('checks navigation and logout for ' + account.role, async () => {
      const fixture = await open('/login');
      const root = fixture.nativeElement as HTMLElement;
      const router = TestBed.inject(Router);
      const roleButton = Array.from(root.querySelectorAll('aside button')).find(
        b => b.textContent?.trim() === account.role
      ) as HTMLButtonElement;
      roleButton.click();
      await fixture.whenStable();
      const password = root.querySelector<HTMLInputElement>('#password')!;
      password.value = TestBed.inject(AuthService).demoCode!;
      password.dispatchEvent(new Event('input'));
      root.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
      await fixture.whenStable();
      expect(router.url).toBe('/verwaltung');
      const allowed = account.role !== 'Mitarbeiter';
      expect(!!root.querySelector('a')).toBe(allowed);
      await router.navigateByUrl('/fragen/bearbeiten');
      await fixture.whenStable();
      expect(router.url).toBe(allowed ? '/fragen/bearbeiten' : '/verwaltung');
      root.querySelector<HTMLButtonElement>('button.primary')!.click();
      await fixture.whenStable();
      expect(router.url).toBe('/login');
      await router.navigateByUrl('/verwaltung');
      expect(router.url).toBe('/login');
    });
  }
});
