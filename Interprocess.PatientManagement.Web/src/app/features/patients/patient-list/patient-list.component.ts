import { Component, inject, signal, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { PatientService } from '../../../core/services/patient.service';
import { NotificationService } from '../../../core/services/notification.service';
import { DialogService } from '../../../shared/components/confirm-dialog/dialog.service';
import { Patient, StatusType, PatientFilter } from '../../../core/models/patient.model';
import { DataTableComponent } from '../../../shared/components/data-table/data-table.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { TableColumn, TableAction } from '../../../shared/interfaces/table.interface';
import { CpfPipe } from '../../../shared/pipes/cpf.pipe';
import { GenderPipe } from '../../../shared/pipes/gender.pipe';
import { StatusPipe } from '../../../shared/pipes/status.pipe';
import { DateBrPipe } from '../../../shared/pipes/date-br.pipe';

@Component({
  selector: 'app-patient-list',
  standalone: true,
  imports: [FormsModule, DataTableComponent, PageHeaderComponent],
  templateUrl: './patient-list.component.html',
  styleUrl: './patient-list.component.scss'
})
export class PatientListComponent implements OnInit {
  private readonly service = inject(PatientService);
  protected readonly router = inject(Router);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(DialogService);

  private readonly cpfPipe = new CpfPipe();
  private readonly genderPipe = new GenderPipe();
  private readonly statusPipe = new StatusPipe();
  private readonly datePipe = new DateBrPipe();

  protected readonly loading = signal(false);
  protected readonly patients = signal<Patient[]>([]);

  protected filterName = '';
  protected filterCpf = '';
  protected filterStatus = '';

  readonly StatusType = StatusType;

  readonly columns: TableColumn[] = [
    { key: 'fullName', label: 'Nome' },
    { key: 'cpf', label: 'CPF', format: (v) => this.cpfPipe.transform(v as string) },
    { key: 'birthDate', label: 'Nascimento', format: (v) => this.datePipe.transform(v as string) },
    { key: 'gender', label: 'Sexo', format: (v) => this.genderPipe.transform(v as number) },
    { key: 'status', label: 'Status', format: (v) => this.statusPipe.transform(v as number) }
  ];

  readonly actions: TableAction[] = [
    {
      label: 'Editar',
      class: 'primary',
      handler: (row) => { const p = row as Patient; this.router.navigate(['/patients', p.id, 'edit']); }
    },
    {
      label: 'Inativar',
      class: 'danger',
      visible: (row) => (row as Patient).status === StatusType.Active,
      handler: (row) => this.confirmInactivate(row as Patient)
    }
  ];

  ngOnInit(): void { this.load(); }

  protected load(): void {
    this.loading.set(true);
    const filter: PatientFilter = {};
    if (this.filterName) filter.fullName = this.filterName;
    if (this.filterCpf) filter.cpf = this.filterCpf;
    if (this.filterStatus) filter.status = Number(this.filterStatus) as StatusType;

    this.service.getAll(filter).subscribe({
      next: (res) => {
        this.patients.set(res.data ?? []);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  protected clearFilters(): void {
    this.filterName = '';
    this.filterCpf = '';
    this.filterStatus = '';
    this.load();
  }

  private async confirmInactivate(patient: Patient): Promise<void> {
    const confirmed = await this.dialog.open(
      'Inativar paciente',
      `Deseja inativar o paciente "${patient.fullName}"? Esta ação pode ser revertida editando o paciente.`,
      'Inativar'
    );
    if (!confirmed) return;

    this.service.inactivate(patient.id).subscribe({
      next: () => {
        this.notification.success('Paciente inativado com sucesso.');
        this.load();
      }
    });
  }
}
