import { CatalogVersion } from './catalog';

// Fiktiver Katalog für die Entwicklung bis zur Anbindung von GET /api/catalog/current.
export const mockCatalog: CatalogVersion = {
  catalogVersionId: 1,
  questions: [
    {
      id: 1,
      key: 'bestehende_heizung',
      text: 'Womit heizen Sie derzeit?',
      position: 1,
      pageNumber: 1,
      isActive: true,
      answerType: 'Enum',
      answerOptions: [
        { id: 1, text: 'Öl', position: 1 },
        { id: 2, text: 'Gas', position: 2 },
        { id: 3, text: 'Pellets', position: 3 },
        { id: 4, text: 'Wärmepumpe', position: 4 },
        { id: 5, text: 'Sonstiges', position: 5 },
      ],
    },
    {
      id: 2,
      key: 'wohnflaeche',
      text: 'Wie groß ist die beheizte Fläche?',
      position: 2,
      pageNumber: 1,
      isActive: true,
      answerType: 'Number',
      unit: 'm²',
    },
    {
      id: 3,
      key: 'warmwasser',
      text: 'Erwärmt Ihre Heizung auch das Brauchwasser?',
      position: 3,
      pageNumber: 1,
      isActive: true,
      answerType: 'Boolean',
    },
  ],
};
