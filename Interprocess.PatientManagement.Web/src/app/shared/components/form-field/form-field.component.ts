import { Component, input } from '@angular/core';
import { AbstractControl } from '@angular/forms';

@Component({
  selector: 'app-form-field',
  standalone: true,
  template: `
    <div class="form-field" [class.has-error]="hasError()">
      @if (label()) {
        <label [for]="fieldId()">
          {{ label() }}
          @if (required()) { <span class="required">*</span> }
        </label>
      }
      <ng-content />
      @if (hasError()) {
        <span class="error-msg">{{ errorMessage() }}</span>
      }
    </div>
  `,
  styleUrl: './form-field.component.scss'
})
export class FormFieldComponent {
  label = input('');
  fieldId = input('');
  required = input(false);
  control = input<AbstractControl | null>(null);

  hasError(): boolean {
    const c = this.control();
    return !!(c && c.invalid && (c.dirty || c.touched));
  }

  errorMessage(): string {
    const c = this.control();
    if (!c?.errors) return '';
    if (c.errors['required']) return 'Campo obrigatório.';
    if (c.errors['email']) return 'E-mail inválido.';
    if (c.errors['invalidCpf']) return 'CPF inválido.';
    if (c.errors['minlength']) return `Mínimo de ${c.errors['minlength'].requiredLength} caracteres.`;
    if (c.errors['maxlength']) return `Máximo de ${c.errors['maxlength'].requiredLength} caracteres.`;
    if (c.errors['futureDate']) return 'A data não pode ser futura.';
    if (c.errors['pastDate']) return 'A data não pode ser anterior a hoje.';
    return 'Valor inválido.';
  }
}
