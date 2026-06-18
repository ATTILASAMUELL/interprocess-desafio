import { Component, inject, signal, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AttendanceService } from '../../../core/services/attendance.service';
import { PatientService } from '../../../core/services/patient.service';
import { NotificationService } from '../../../core/services/notification.service';
import { Patient, StatusType } from '../../../core/models/patient.model';
import { FormFieldComponent } from '../../../shared/components/form-field/form-field.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { LoadingComponent } from '../../../shared/components/loading/loading.component';


@Component({
  selector: 'app-attendance-form',
  standalone: true,
  imports: [ReactiveFormsModule, FormFieldComponent, PageHeaderComponent, LoadingComponent],
  templateUrl: './attendance-form.component.html',
  styleUrl: './attendance-form.component.scss'
})
export class AttendanceFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(AttendanceService);
  private readonly patientService = inject(PatientService);
  private readonly route = inject(ActivatedRoute);
  protected readonly router = inject(Router);
  private readonly notification = inject(NotificationService);

  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly loadingPatients = signal(true);
  protected readonly isEdit = signal(false);
  protected readonly patients = signal<Patient[]>([]);

  readonly StatusType = StatusType;

  protected readonly form = this.fb.group({
    patientId:      ['', Validators.required],
    attendanceDate: ['', Validators.required],
    description:    ['', Validators.required],
    status:         [StatusType.Active, Validators.required]
  });

  ngOnInit(): void {
    this.loadPatients();
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.loadAttendance(id);
    }
  }

  private loadPatients(): void {
    this.loadingPatients.set(true);
    this.patientService.getAll({ status: StatusType.Active }).subscribe({
      next: (res) => {
        this.patients.set(res.data ?? []);
        this.loadingPatients.set(false);
      },
      error: () => {
        this.notification.error('Erro ao carregar pacientes.');
        this.loadingPatients.set(false);
      }
    });
  }

  private loadAttendance(id: string): void {
    this.loading.set(true);
    this.service.getById(id).subscribe({
      next: (res) => {
        if (res.data) {
          const date = new Date(res.data.attendanceDate);
          const localDate = new Date(date.getTime() - date.getTimezoneOffset() * 60000)
            .toISOString()
            .slice(0, 16);
          this.form.patchValue({ ...res.data, attendanceDate: localDate });
        }
        this.loading.set(false);
      },
      error: () => {
        this.notification.error('Atendimento não encontrado.');
        this.router.navigate(['/attendances']);
      }
    });
  }

  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.saving.set(true);
    const raw = this.form.getRawValue();
    const payload = {
      patientId:      raw.patientId!,
      attendanceDate: new Date(raw.attendanceDate!).toISOString(),
      description:    raw.description!,
      status:         raw.status!
    };

    const id = this.route.snapshot.paramMap.get('id');
    const request$ = id
      ? this.service.update(id, payload)
      : this.service.create(payload);

    request$.subscribe({
      next: () => {
        this.notification.success(id ? 'Atendimento atualizado com sucesso.' : 'Atendimento registrado com sucesso.');
        this.router.navigate(['/attendances']);
      },
      error: (err) => {
        const apiErrors: string[] = err.error?.errors ?? [];
        if (apiErrors.length > 0) {
          apiErrors.forEach(e => this.notification.error(e));
        } else {
          this.notification.error(err.error?.message ?? 'Erro ao salvar atendimento.');
        }
        this.saving.set(false);
      }
    });
  }
}
