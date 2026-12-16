import { Routes } from '@angular/router';
import { Configurator } from './configurator';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'heizungskonfigurator' },
  { path: 'heizungskonfigurator', component: Configurator },
];
