import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { CatalogService } from './catalog.service';
import { Configurator } from './configurator';
import { mockCatalog } from './mock-catalog';

describe('KON-02 – Eingabe laut Fragenkatalog', () => {
  async function render() {
    const fixture = TestBed.createComponent(Configurator);
    fixture.detectChanges();
    await fixture.whenStable();
    const page: HTMLElement = fixture.nativeElement;
    return { page, component: fixture.componentInstance };
  }

  it('zeigt die Auswahlmöglichkeiten und ersetzt die vorherige Auswahl', async () => {
    const { page, component } = await render();
    const select = page.querySelector('select')!;
    expect(select.multiple).toBe(false);
    expect(select.selectedIndex).toBe(0);
    expect(Array.from(select.options).slice(1).map((option) => option.text)).toEqual([
      'Öl', 'Gas', 'Pellets', 'Wärmepumpe', 'Sonstiges',
    ]);
    for (const value of ['Öl', 'Gas']) {
      select.value = value;
      select.dispatchEvent(new Event('change'));
      expect(component.answers['bestehende_heizung']).toBe(value);
      expect(select.selectedOptions.length).toBe(1);
    }
  });

  it('zeigt die Einheit und übernimmt eine Dezimalzahl als Zahl', async () => {
    const { page, component } = await render();
    const input = page.querySelector<HTMLInputElement>('input[type=number]')!;
    expect(input.closest('fieldset')?.textContent).toContain('m²');
    input.value = '85.5';
    input.dispatchEvent(new Event('input'));
    expect(component.answers['wohnflaeche']).toBe(85.5);
  });

  it('unterscheidet eine unbeantwortete Frage von Ja und Nein', async () => {
    const { page, component } = await render();
    const radios = page.querySelectorAll<HTMLInputElement>('input[type=radio]');
    expect(radios.length).toBe(2);
    expect(component.answers['warmwasser']).toBeUndefined();
    radios[0].click();
    expect(component.answers['warmwasser']).toBe(true);
    radios[1].click();
    expect(component.answers['warmwasser']).toBe(false);
    expect(radios[0].checked).toBe(false);
  });

  it('übernimmt die Katalogversion und zeigt nur aktive Fragen in Positionsreihenfolge', async () => {
    const [heating, area, water] = mockCatalog.questions;
    TestBed.overrideProvider(CatalogService, {
      useValue: {
        getCurrentCatalog: () => of({
          catalogVersionId: 7,
          questions: [water, { ...heating, isActive: false }, area],
        }),
      },
    });
    const { page, component } = await render();
    expect(component.catalog()?.catalogVersionId).toBe(7);
    expect(Array.from(page.querySelectorAll('legend'), (legend) => legend.textContent))
      .toEqual([area.text, water.text]);
  });
});
