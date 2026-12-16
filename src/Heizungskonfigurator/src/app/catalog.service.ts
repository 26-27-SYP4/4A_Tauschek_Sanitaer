import { Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';
import { CatalogVersion } from './catalog';
import { mockCatalog } from './mock-catalog';

@Injectable({ providedIn: 'root' })
export class CatalogService {
  getCurrentCatalog(): Observable<CatalogVersion> {
    return of(mockCatalog);
  }
}
