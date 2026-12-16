import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { vi } from 'vitest';
import { App } from './app';
import { routes } from './app.routes';
import { AuthService } from './auth.service';
import { Account, AuthProvider, DemoAuthProvider } from './auth.provider';

const demoAccounts = new DemoAuthProvider().demo!.accounts;

describe('App', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes), { provide: AuthProvider, useClass: DemoAuthProvider }],
    });
  });

  async function open(path: string) {
    const fixture = TestBed.createComponent(App);
    expect(fixture.componentInstance).toBeTruthy();
    fixture.detectChanges();
    await TestBed.inject(Router).navigateByUrl(path);
    await fixture.whenStable();
    return fixture;
  }

  async function submitDemo(
    fixture: ComponentFixture<App>,
    account: Account,
    code = TestBed.inject(AuthService).demo!.code,
  ) {
    const root = fixture.nativeElement as HTMLElement;
    const roleButton = Array.from(root.querySelectorAll<HTMLButtonElement>('aside button')).find(
      button => button.textContent?.trim() === account.role
    );
    roleButton!.click();
    await fixture.whenStable();
    const password = root.querySelector<HTMLInputElement>('#password')!;
    password.value = code;
    password.dispatchEvent(new Event('input'));
    root.querySelector<HTMLButtonElement>('button[type=submit]')!.click();
  }

  it('shows the login title for protected deep links', async () => {
    const fixture = await open('/fragen/bearbeiten');
    expect(TestBed.inject(Router).url).toBe('/login');
    expect(fixture.nativeElement.querySelector('h1').textContent).toContain('Anmelden');
  });

  it('rejects invalid credentials', async () => {
    const auth = TestBed.inject(AuthService);
    expect(await auth.login(demoAccounts[0].email, '')).toBe(false);
    expect(await auth.login('unknown@example.invalid', auth.demo!.code)).toBe(false);
    expect(auth.user()).toBeNull();
  });

  it('keeps the original path, filters and fragment after a failed login and retry', async () => {
    const target = '/fragen/bearbeiten?ansicht=entwurf#regeln';
    const fixture = await open(target);
    await submitDemo(fixture, demoAccounts[2], 'falsch');
    await fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe('/login');
    expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain('Passwort ist falsch');
    await submitDemo(fixture, demoAccounts[2]);
    await fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe(target);
    expect(fixture.nativeElement.querySelector('h1').textContent).toBe('Entwurf bearbeiten');
  });

  it('checks permissions again when returning to an editor link', async () => {
    const fixture = await open('/fragen/bearbeiten');
    await submitDemo(fixture, demoAccounts[0]);
    await fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe('/403');
    expect(fixture.nativeElement.querySelector('h1').textContent).toBe('Zugriff verweigert');
  });

  it('ignores a return URL supplied as a login query parameter', async () => {
    const fixture = await open('/login?returnUrl=https%3A%2F%2Fexample.invalid');
    await submitDemo(fixture, demoAccounts[0]);
    await fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe('/verwaltung');
  });

  it('shows a guarded 404 for an unknown link and keeps the root as dashboard', async () => {
    const fixture = await open('/unbekannt/seite');
    const router = TestBed.inject(Router);
    expect(router.url).toBe('/login');
    await submitDemo(fixture, demoAccounts[0]);
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('h1').textContent).toBe('Seite nicht gefunden');
    expect(fixture.nativeElement.querySelector('small').textContent).toContain('404');
    fixture.nativeElement.querySelector('main a').click();
    await fixture.whenStable();
    expect(router.url).toBe('/verwaltung');
    await router.navigateByUrl('/fragen');
    await router.navigateByUrl('/');
    expect(router.url).toBe('/verwaltung');
  });

  it('locks the form and accepts only one request while waiting for the provider', async () => {
    const fixture = await open('/login');
    const root = fixture.nativeElement as HTMLElement;
    let finish!: (value: Account | null) => void;
    const response = new Promise<Account | null>(resolve => { finish = resolve; });
    const login = vi.spyOn(TestBed.inject(AuthProvider), 'login').mockReturnValueOnce(response);
    root.querySelector<HTMLButtonElement>('.toggle')!.click();
    await submitDemo(fixture, demoAccounts[0]);
    fixture.detectChanges();
    const form = root.querySelector('form')!;
    expect(form.getAttribute('aria-busy')).toBe('true');
    expect(form.textContent).toContain('Anmeldung läuft');
    expect(root.querySelector<HTMLInputElement>('#password')!.type).toBe('password');
    expect(root.querySelector('button:enabled')).toBeNull();
    expect(root.querySelector('input:not([readonly])')).toBeNull();
    form.dispatchEvent(new Event('submit', { cancelable: true }));
    expect(login).toHaveBeenCalledTimes(1);
    finish(null);
    await vi.waitFor(() => expect(form.getAttribute('aria-busy')).toBe('false'));
    expect(root.querySelector('button:disabled, input[readonly]')).toBeNull();
  });

  it.each([
    [0, 'Keine Verbindung zum Server'],
    [401, 'E-Mail-Adresse oder Passwort ist falsch'],
    [503, 'Anmeldedienst ist derzeit nicht verfügbar'],
  ] as const)('handles HTTP status %i and permits a retry', async (status, message) => {
    const fixture = await open('/fragen');
    const root = fixture.nativeElement as HTMLElement;
    vi.spyOn(TestBed.inject(AuthProvider), 'login').mockRejectedValueOnce(
      new HttpErrorResponse({ status, error: 'Interne Fehlermeldung' })
    );
    await submitDemo(fixture, demoAccounts[0]);
    await fixture.whenStable();
    expect(root.querySelector('[role=alert]')?.textContent).toContain(message);
    expect(root.textContent).not.toContain('Interne Fehlermeldung');
    expect(root.querySelector<HTMLInputElement>('#password')!.value).toBe('');
    expect(TestBed.inject(AuthService).user()).toBeNull();
    await submitDemo(fixture, demoAccounts[0]);
    await fixture.whenStable();
    expect(TestBed.inject(Router).url).toBe('/fragen');
  });

  it('ends the local session even when server logout fails', async () => {
    const fixture = await open('/login');
    await submitDemo(fixture, demoAccounts[0]);
    await fixture.whenStable();
    let fail!: (error: Error) => void;
    const response = new Promise<void>((_, reject) => { fail = reject; });
    vi.spyOn(TestBed.inject(AuthProvider), 'logout').mockReturnValueOnce(response);
    fixture.nativeElement.querySelector('header button').click();
    fixture.detectChanges();
    expect(TestBed.inject(AuthService).user()).toBeNull();
    expect(fixture.nativeElement.querySelector('main').textContent).toContain('Abmeldung läuft');
    expect(fixture.nativeElement.textContent).not.toContain('Dashboard');
    fail(new Error('offline'));
    await vi.waitFor(() => expect(TestBed.inject(Router).url).toBe('/login'));
    await fixture.whenStable();
    expect(fixture.nativeElement.querySelector('[role=alert]').textContent).toContain('lokal abgemeldet');
    expect(fixture.nativeElement.querySelector('h1').textContent).toBe('Anmelden');
  });

  it('can use an asynchronous provider without demo controls', async () => {
    TestBed.overrideProvider(AuthProvider, { useValue: {
      available: true, demo: null,
      login: async () => demoAccounts[0],
      logout: async () => {},
    } });
    const fixture = await open('/login');
    expect(fixture.nativeElement.querySelector('form')).toBeTruthy();
    expect(fixture.nativeElement.querySelector('aside')).toBeNull();
    const auth = TestBed.inject(AuthService);
    expect(await auth.login(demoAccounts[0].email, '')).toBe(true);
    expect(auth.user()).toEqual(demoAccounts[0]);
    await auth.logout();
    expect(auth.user()).toBeNull();
  });

  for (const account of demoAccounts) {
    it('checks navigation and logout for ' + account.role, async () => {
      const fixture = await open('/login');
      const root = fixture.nativeElement as HTMLElement;
      const router = TestBed.inject(Router);
      await submitDemo(fixture, account);
      await fixture.whenStable();
      expect(router.url).toBe('/verwaltung');
      const allowed = account.role !== 'Mitarbeiter';
      expect(root.querySelector('h1')?.textContent).toBe('Dashboard');
      expect(root.querySelector('header')?.textContent).toContain(account.email);
      expect(root.querySelector('header')?.textContent).toContain(account.role);
      expect(!!root.querySelector('nav a[href="/fragen/bearbeiten"]')).toBe(allowed);
      await router.navigateByUrl('/fragen');
      await fixture.whenStable();
      expect(root.querySelector('h1')?.textContent).toBe('Fragen und Regeln');
      await router.navigateByUrl('/fragen/bearbeiten');
      await fixture.whenStable();
      expect(router.url).toBe(allowed ? '/fragen/bearbeiten' : '/403');
      expect(root.querySelector('h1')?.textContent).toBe(allowed ? 'Entwurf bearbeiten' : 'Zugriff verweigert');
      if (!allowed) {
        root.querySelector<HTMLAnchorElement>('main a')!.click();
        await fixture.whenStable();
        expect(router.url).toBe('/verwaltung');
      }
      root.querySelector<HTMLButtonElement>('button.primary')!.click();
      await fixture.whenStable();
      expect(router.url).toBe('/login');
      await router.navigateByUrl('/verwaltung');
      expect(router.url).toBe('/login');
    });
  }
});
