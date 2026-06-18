import { Component, inject, signal, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators, AbstractControl, ValidationErrors } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { PatientService } from '../../../core/services/patient.service';
import { AddressService } from '../../../core/services/address.service';
import { NotificationService } from '../../../core/services/notification.service';
import { Gender, StatusType } from '../../../core/models/patient.model';
import { FormFieldComponent } from '../../../shared/components/form-field/form-field.component';
import { PageHeaderComponent } from '../../../shared/components/page-header/page-header.component';
import { LoadingComponent } from '../../../shared/components/loading/loading.component';
import { CpfMaskDirective } from '../../../shared/directives/cpf-mask.directive';

function cpfValidator(control: AbstractControl): ValidationErrors | null {
  const value = (control.value ?? '').replace(/\D/g, '');
  if (!value) return null;
  if (value.length !== 11 || /^(\d)\1+$/.test(value)) return { invalidCpf: true };

  let sum = 0;
  for (let i = 0; i < 9; i++) sum += parseInt(value[i]) * (10 - i);
  let check = (sum * 10) % 11;
  if (check >= 10) check = 0;
  if (check !== parseInt(value[9])) return { invalidCpf: true };

  sum = 0;
  for (let i = 0; i < 10; i++) sum += parseInt(value[i]) * (11 - i);
  check = (sum * 10) % 11;
  if (check >= 10) check = 0;
  if (check !== parseInt(value[10])) return { invalidCpf: true };

  return null;
}

function pastDateValidator(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;
  return new Date(control.value) >= new Date() ? { futureDate: true } : null;
}

@Component({
  selector: 'app-patient-form',
  standalone: true,
  imports: [ReactiveFormsModule, FormFieldComponent, PageHeaderComponent, LoadingComponent, CpfMaskDirective],
  templateUrl: './patient-form.component.html',
  styleUrl: './patient-form.component.scss'
})
export class PatientFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(PatientService);
  private readonly addressService = inject(AddressService);
  private readonly route = inject(ActivatedRoute);
  protected readonly router = inject(Router);
  private readonly notification = inject(NotificationService);

  protected readonly loading = signal(false);
  protected readonly saving = signal(false);
  protected readonly loadingCep = signal(false);
  protected readonly isEdit = signal(false);

  readonly Gender = Gender;
  readonly StatusType = StatusType;

  protected readonly form = this.fb.group({
    fullName:   ['', [Validators.required, Validators.maxLength(200)]],
    birthDate:  ['', [Validators.required, pastDateValidator]],
    cpf:        ['', [Validators.required, cpfValidator]],
    gender:     [null as Gender | null, Validators.required],
    zipCode:    [''],
    city:       [''],
    district:   [''],
    street:     [''],
    complement: [''],
    status:     [StatusType.Active, Validators.required]
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit.set(true);
      this.loadPatient(id);
    }
  }

  private loadPatient(id: string): void {
    this.loading.set(true);
    this.service.getById(id).subscribe({
      next: (res) => {
        if (res.data) {
          this.form.patchValue({
            ...res.data,
            gender: res.data.gender as unknown as Gender,
            status: res.data.status as unknown as StatusType
          });
        }
        this.loading.set(false);
      },
      error: () => {
        this.notification.error('Paciente não encontrado.');
        this.router.navigate(['/patients']);
      }
    });
  }

  protected onZipCodeInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    let v = input.value.replace(/\D/g, '').slice(0, 8);
    if (v.length > 5) v = `${v.slice(0, 5)}-${v.slice(5)}`;
    input.value = v;
    this.form.get('zipCode')?.setValue(v, { emitEvent: false });
  }

  protected onZipCodeBlur(): void {
    const raw = (this.form.get('zipCode')?.value ?? '').replace(/\D/g, '');
    if (raw.length !== 8) return;

    this.loadingCep.set(true);
    this.addressService.getByCep(raw).subscribe({
      next: (res) => {
        if (res.data) {
          this.form.patchValue({
            street:   res.data.street,
            district: res.data.district,
            city:     res.data.city
          });
        } else {
          this.notification.warning('CEP não encontrado.');
        }
        this.loadingCep.set(false);
      },
      error: () => {
        this.notification.error('Erro ao buscar o CEP.');
        this.loadingCep.set(false);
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
      fullName:   raw.fullName!,
      birthDate:  raw.birthDate!,
      cpf:        raw.cpf!,
      gender:     raw.gender!,
      zipCode:    raw.zipCode || null,
      city:       raw.city || null,
      district:   raw.district || null,
      street:     raw.street || null,
      complement: raw.complement || null,
      status:     raw.status!
    };

    const id = this.route.snapshot.paramMap.get('id');
    const request$ = id
      ? this.service.update(id, payload)
      : this.service.create(payload);

    request$.subscribe({
      next: () => {
        this.notification.success(id ? 'Paciente atualizado com sucesso.' : 'Paciente cadastrado com sucesso.');
        this.router.navigate(['/patients']);
      },
      error: (err) => {
        const apiErrors: string[] = err.error?.errors ?? [];
        if (apiErrors.length > 0) {
          apiErrors.forEach(e => this.notification.error(e));
        } else {
          this.notification.error(err.error?.message ?? 'Erro ao salvar paciente.');
        }
        this.saving.set(false);
      }
    });
  }
}
