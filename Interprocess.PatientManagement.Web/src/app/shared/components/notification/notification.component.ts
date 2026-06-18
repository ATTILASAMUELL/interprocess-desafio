import { Component, inject } from '@angular/core';
import { NotificationService } from '../../../core/services/notification.service';

@Component({
  selector: 'app-notification',
  standalone: true,
  template: `
    <div class="notification-container">
      @for (n of notification.notifications(); track n.id) {
        <div class="notification" [class]="n.type" (click)="notification.dismiss(n.id)">
          <span class="icon">{{ icons[n.type] }}</span>
          <span class="message">{{ n.message }}</span>
        </div>
      }
    </div>
  `,
  styleUrl: './notification.component.scss'
})
export class NotificationComponent {
  protected readonly notification = inject(NotificationService);

  readonly icons: Record<string, string> = {
    success: '✓',
    error: '✕',
    warning: '⚠',
    info: 'ℹ'
  };
}
