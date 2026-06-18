import { Component, inject, signal, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AttendanceService } from '../../../core/services/attendance.service';
import { PatientService } from '../../../core/services/patient.service';
import { NotificationService } from '../../../core/services/notification.service';
import { DialogService } from '../../../shared/components/confirm-dialog/dialog.service';
import { Attendance, AttendanceFilter } from '../../../core/models/attendance.model';
import { Patient, StatusType } from '../../../core/models/patient.model';
import { DataTableComponent } from '../../../shared/components/data-table/data-table.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { TableColumn, TableAction } from '../../../shared/interfaces/table.interface';
import { StatusPipe } from '../../../shared/pipes/status.pipe';
import { DateBrPipe } from '../../../shared/pipes/date-br.pipe';

@Component({
  selector: 'app-attendance-list',
  standalone: true,
  imports: [FormsModule, DataTableComponent, PageHeaderComponent],
  templateUrl: './attendance-list.component.html',
  styleUrl: './attendance-list.component.scss'
})
export class AttendanceListComponent implements OnInit {
  private readonly service = inject(AttendanceService);
  private readonly patientService = inject(PatientService);
  protected readonly router = inject(Router);
  private readonly notification = inject(NotificationService);
  private readonly dialog = inject(DialogService);

  private readonly statusPipe = new StatusPipe();
  private readonly datePipe = new DateBrPipe();

  protected readonly loading = signal(false);
  protected readonly attendances = signal<Attendance[]>([]);
  protected readonly patients = signal<Patient[]>([]);

  protected filterPatientId = '';
  protected filterStatus = '';
  protected filterStartDate = '';
  protected filterEndDate = '';

  readonly StatusType = StatusType;

  readonly columns: TableColumn[] = [
    { key: 'patientName', label: 'Paciente' },
    { key: 'attendanceDate', label: 'Data do Atendimento', format: (v) => this.datePipe.transform(v as string, true) },
    {
      key: 'description',
      label: 'Descrição',
      format: (v) => { const s = String(v); return s.length > 80 ? s.substring(0, 80) + '...' : s; }
    },
    { key: 'status', label: 'Status', format: (v) => this.statusPipe.transform(v as number) }
  ];

  readonly actions: TableAction[] = [
    {
      label: 'Editar',
      class: 'primary',
      handler: (row) => { const a = row as Attendance; this.router.navigate(['/attendances', a.id, 'edit']); }
    },
    {
      label: 'Inativar',
      class: 'danger',
      visible: (row) => (row as Attendance).status === StatusType.Active,
      handler: (row) => this.confirmInactivate(row as Attendance)
    }
  ];

  ngOnInit(): void {
    this.loadPatients();
    this.load();
  }

  private loadPatients(): void {
    this.patientService.getAll().subscribe({
      next: (res) => this.patients.set(res.data ?? [])
    });
  }

  protected load(): void {
    this.loading.set(true);
    const filter: AttendanceFilter = {};
    if (this.filterPatientId) filter.patientId = this.filterPatientId;
    if (this.filterStatus) filter.status = Number(this.filterStatus) as StatusType;
    if (this.filterStartDate) filter.startDate = new Date(this.filterStartDate).toISOString();
    if (this.filterEndDate) filter.endDate = new Date(this.filterEndDate + 'T23:59:59').toISOString();

    this.service.getAll(filter).subscribe({
      next: (res) => {
        this.attendances.set(res.data ?? []);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  protected clearFilters(): void {
    this.filterPatientId = '';
    this.filterStatus = '';
    this.filterStartDate = '';
    this.filterEndDate = '';
    this.load();
  }

  private async confirmInactivate(attendance: Attendance): Promise<void> {
    const confirmed = await this.dialog.open(
      'Inativar atendimento',
      `Deseja inativar o atendimento de "${attendance.patientName}"?`,
      'Inativar'
    );
    if (!confirmed) return;

    this.service.inactivate(attendance.id).subscribe({
      next: () => {
        this.notification.success('Atendimento inativado com sucesso.');
        this.load();
      }
    });
  }
}
