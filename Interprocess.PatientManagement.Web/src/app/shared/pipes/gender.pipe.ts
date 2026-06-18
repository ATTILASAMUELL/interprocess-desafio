import { Pipe, PipeTransform } from '@angular/core';
import { Gender } from '../../core/models/patient.model';

const GENDER_LABELS: Record<Gender, string> = {
  [Gender.Male]: 'Masculino',
  [Gender.Female]: 'Feminino',
  [Gender.Other]: 'Outro'
};

@Pipe({ name: 'gender', standalone: true })
export class GenderPipe implements PipeTransform {
  transform(value: Gender | null | undefined): string {
    if (value === null || value === undefined) return '';
    return GENDER_LABELS[value] ?? '';
  }
}
