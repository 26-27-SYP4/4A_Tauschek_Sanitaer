import { AuthProvider, DemoAuthProvider } from './auth.provider';
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';

import { BASE_PATH } from './swagger';
import {environment} from '../environments/environment'

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    { provide: AuthProvider, useClass: DemoAuthProvider },
    {provide: BASE_PATH, useValue: environment.apiRoot}
  ]
};
