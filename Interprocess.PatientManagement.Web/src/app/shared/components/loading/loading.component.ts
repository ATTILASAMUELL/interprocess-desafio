import { Component, input } from '@angular/core';

@Component({
  selector: 'app-loading',
  standalone: true,
  template: `
    @if (visible()) {
      <div class="loading-overlay" [class.inline]="inline()">
        <div class="spinner"></div>
        @if (label()) {
          <span class="label">{{ label() }}</span>
        }
      </div>
    }
  `,
  styleUrl: './loading.component.scss'
})
export class LoadingComponent {
  visible = input(true);
  inline = input(false);
  label = input('Carregando...');
}
