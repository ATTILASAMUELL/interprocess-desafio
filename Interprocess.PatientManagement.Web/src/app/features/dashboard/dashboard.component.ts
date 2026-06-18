import { Component, inject, signal, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { PatientService } from '../../core/services/patient.service';
import { AttendanceService } from '../../core/services/attendance.service';
import { Patient, StatusType } from '../../core/models/patient.model';
import { Attendance } from '../../core/models/attendance.model';
import { LoadingComponent } from '../../shared/components/loading/loading.component';
import { CpfPipe } from '../../shared/pipes/cpf.pipe';
import { DateBrPipe } from '../../shared/pipes/date-br.pipe';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink, LoadingComponent, CpfPipe, DateBrPipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  private readonly patientService = inject(PatientService);
  private readonly attendanceService = inject(AttendanceService);

  protected readonly loading = signal(true);
  protected readonly totalPatients = signal(0);
  protected readonly activePatients = signal(0);
  protected readonly totalAttendances = signal(0);
  protected readonly todayAttendances = signal(0);
  protected readonly recentPatients = signal<Patient[]>([]);
  protected readonly recentAttendances = signal<Attendance[]>([]);

  readonly StatusType = StatusType;

  ngOnInit(): void {
    forkJoin({
      patients: this.patientService.getAll(),
      attendances: this.attendanceService.getAll()
    }).subscribe({
      next: ({ patients, attendances }) => {
        const p = patients.data ?? [];
        this.totalPatients.set(p.length);
        this.activePatients.set(p.filter(x => x.status === StatusType.Active).length);
        this.recentPatients.set([...p].reverse().slice(0, 5));

        const a = attendances.data ?? [];
        this.totalAttendances.set(a.length);
        const today = new Date().toISOString().slice(0, 10);
        this.todayAttendances.set(a.filter(x => x.attendanceDate?.slice(0, 10) === today).length);
        this.recentAttendances.set(
          [...a].sort((x, y) => new Date(y.attendanceDate).getTime() - new Date(x.attendanceDate).getTime()).slice(0, 5)
        );
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }
}
