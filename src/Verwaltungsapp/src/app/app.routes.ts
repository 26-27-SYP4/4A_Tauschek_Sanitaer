import { inject } from '@angular/core';
import { CanActivateFn, Router, Routes } from '@angular/router';
import { AuthService } from './auth.service';
import { Login } from './login';
import { Verwaltung } from './verwaltung';

const signedIn: CanActivateFn = () =>
  !!inject(AuthService).user() || inject(Router).parseUrl('/login');

const catalogEditor: CanActivateFn = () =>
  inject(AuthService).canEditCatalog() || inject(Router).parseUrl('/verwaltung');

const signedOut: CanActivateFn = () =>
  !inject(AuthService).user() || inject(Router).parseUrl('/verwaltung');

export const routes: Routes = [
  { path: 'login', component: Login, canActivate: [signedOut] },
  { path: 'verwaltung', component: Verwaltung, canActivate: [signedIn] },
  { path: 'fragen/bearbeiten', component: Verwaltung, canActivate: [signedIn, catalogEditor], data: { edit: true } },
  { path: '**', redirectTo: 'verwaltung' },
];
