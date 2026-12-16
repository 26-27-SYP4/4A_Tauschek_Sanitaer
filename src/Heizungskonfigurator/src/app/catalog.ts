export interface CatalogVersion {
  catalogVersionId: number;
  questions: Question[];
}

export interface Question {
  id: number;
  key: string;
  text: string;
  position: number;
  pageNumber: number;
  isActive: boolean;
  answerType: 'Enum' | 'Number' | 'Boolean';
  answerOptions?: AnswerOption[];
  unit?: string;
}

export interface AnswerOption {
  id: number;
  text: string;
  position: number;
}
