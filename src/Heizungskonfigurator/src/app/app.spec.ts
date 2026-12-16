import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes)],
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    expect(fixture.componentInstance).toBeTruthy();
  });

  for (const path of ['/', '/heizungskonfigurator']) {
    it(`öffnet den Heizungskonfigurator über ${path} ohne Anmeldung`, async () => {
      const fixture = TestBed.createComponent(App);
      fixture.detectChanges();
      const router = TestBed.inject(Router);
      await router.navigateByUrl(path);
      await fixture.whenStable();

      const page: HTMLElement = fixture.nativeElement;
      expect(router.url).toBe('/heizungskonfigurator');
      expect(page.querySelector('h1')?.textContent?.trim()).toBe('Heizungskonfigurator');
      expect(page.querySelector('form, input[type="password"]')).toBeNull();
    });
  }
});
