import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { map } from 'rxjs';
import { CatalogService } from './catalog.service';

@Component({
  selector: 'app-configurator',
  imports: [FormsModule],
  templateUrl: './configurator.html',
})
export class Configurator {
  readonly catalog = toSignal(
    inject(CatalogService).getCurrentCatalog().pipe(
      map((catalog) => ({
        catalogVersionId: catalog.catalogVersionId,
        questions: catalog.questions
          .filter((question) => question.isActive)
          .sort((a, b) => a.position - b.position)
          .map((question) => ({
            ...question,
            answerOptions: [...(question.answerOptions ?? [])].sort((a, b) => a.position - b.position),
          })),
      })),
    ),
  );

  readonly answers: Record<string, string | number | boolean | null> = Object.create(null);
}
