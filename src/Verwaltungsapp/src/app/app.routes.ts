import { inject } from '@angular/core';
import { CanActivateFn, RedirectCommand, Router, Routes } from '@angular/router';
import { AuthService } from './auth.service';
import { Login } from './login';
import { Verwaltung } from './verwaltung';

const signedIn: CanActivateFn = (_, state) => {
  if (inject(AuthService).user()) return true;
  return new RedirectCommand(inject(Router).parseUrl('/login'), {
    state: { returnUrl: state.url },
  });
};

const catalogEditor: CanActivateFn = () =>
  inject(AuthService).canEditCatalog() || inject(Router).parseUrl('/403');

const signedOut: CanActivateFn = () =>
  !inject(AuthService).user() || inject(Router).parseUrl('/verwaltung');

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'verwaltung' },
  { path: 'login', component: Login, canActivate: [signedOut] },
  { path: 'verwaltung', component: Verwaltung, canActivate: [signedIn] },
  { path: '403', component: Verwaltung, canActivate: [signedIn] },
  { path: 'fragen', component: Verwaltung, canActivate: [signedIn] },
  { path: 'fragen/bearbeiten', component: Verwaltung, canActivate: [signedIn, catalogEditor] },
  { path: '**', component: Verwaltung, canActivate: [signedIn] },
];
