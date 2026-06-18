import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'dateBr', standalone: true })
export class DateBrPipe implements PipeTransform {
  transform(value: string | null | undefined, showTime = false): string {
    if (!value) return '';
    const date = new Date(value);
    if (isNaN(date.getTime())) return value;

    const formatted = date.toLocaleDateString('pt-BR');
    if (!showTime) return formatted;

    const time = date.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
    return `${formatted} ${time}`;
  }
}
