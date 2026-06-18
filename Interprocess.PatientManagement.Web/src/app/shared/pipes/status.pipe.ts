import { Pipe, PipeTransform } from '@angular/core';
import { StatusType } from '../../core/models/patient.model';

@Pipe({ name: 'status', standalone: true })
export class StatusPipe implements PipeTransform {
  transform(value: StatusType | null | undefined): string {
    if (value === StatusType.Active) return 'Ativo';
    if (value === StatusType.Inactive) return 'Inativo';
    return '';
  }
}
