import { Component, inject } from '@angular/core';
import { DialogService } from './dialog.service';

@Component({
  selector: 'app-confirm-dialog',
  standalone: true,
  template: `
    @if (dialog.state().visible) {
      <div class="overlay" (click)="cancel()">
        <div class="dialog" (click)="$event.stopPropagation()">
          <h3>{{ dialog.state().title }}</h3>
          <p>{{ dialog.state().message }}</p>
          <div class="actions">
            <button class="btn-secondary" (click)="cancel()">Cancelar</button>
            <button class="btn-danger" (click)="confirm()">{{ dialog.state().confirmLabel }}</button>
          </div>
        </div>
      </div>
    }
  `,
  styleUrl: './confirm-dialog.component.scss'
})
export class ConfirmDialogComponent {
  protected readonly dialog = inject(DialogService);

  confirm(): void { this.dialog.confirm(); }
  cancel(): void { this.dialog.cancel(); }
}
