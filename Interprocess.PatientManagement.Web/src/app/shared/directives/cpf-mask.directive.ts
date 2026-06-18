import { Directive, HostListener } from '@angular/core';

@Directive({
  selector: '[cpfMask]',
  standalone: true
})
export class CpfMaskDirective {
  @HostListener('input', ['$event'])
  onInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    let digits = input.value.replace(/\D/g, '').substring(0, 11);

    if (digits.length > 9) {
      digits = digits.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
    } else if (digits.length > 6) {
      digits = digits.replace(/(\d{3})(\d{3})(\d+)/, '$1.$2.$3');
    } else if (digits.length > 3) {
      digits = digits.replace(/(\d{3})(\d+)/, '$1.$2');
    }

    input.value = digits;
    input.dispatchEvent(new Event('input', { bubbles: true }));
  }
}
