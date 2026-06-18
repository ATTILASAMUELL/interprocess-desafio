import { Component, inject, output } from '@angular/core';
import { UpperCasePipe } from '@angular/common';
import { AuthService } from '../../core/services/auth.service';
import { DialogService } from '../../shared/components/confirm-dialog/dialog.service';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [UpperCasePipe],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  protected readonly auth = inject(AuthService);
  private readonly dialog = inject(DialogService);

  menuToggle = output<void>();

  async onLogout(): Promise<void> {
    const confirmed = await this.dialog.open(
      'Sair do sistema',
      'Deseja encerrar sua sessão?',
      'Sair'
    );
    if (confirmed) this.auth.logout();
  }
}
