import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-verwaltung',
  imports: [RouterLink],
  templateUrl: './verwaltung.html',
  styleUrl: './verwaltung.scss',
})
export class Verwaltung {
  protected readonly auth = inject(AuthService);
  protected readonly page = inject(ActivatedRoute).snapshot.routeConfig?.path;
}
