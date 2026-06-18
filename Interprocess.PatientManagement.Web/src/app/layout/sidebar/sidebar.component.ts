import { Component, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

interface NavItem {
  label: string;
  route: string;
  icon: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss'
})
export class SidebarComponent {
  open = input(false);
  close = output<void>();

  readonly navItems: NavItem[] = [
    { label: 'Dashboard',    route: '/dashboard',   icon: 'dashboard' },
    { label: 'Pacientes',    route: '/patients',    icon: 'patients' },
    { label: 'Atendimentos', route: '/attendances', icon: 'attendances' }
  ];
}
