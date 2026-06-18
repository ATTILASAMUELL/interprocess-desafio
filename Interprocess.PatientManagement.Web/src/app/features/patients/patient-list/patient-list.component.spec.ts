import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { PatientListComponent } from './patient-list.component';
import { PatientService } from '../../../core/services/patient.service';
import { NotificationService } from '../../../core/services/notification.service';
import { DialogService } from '../../../shared/components/confirm-dialog/dialog.service';
import { Gender, StatusType } from '../../../core/models/patient.model';
import { of } from 'rxjs';

const mockPatients = [
  {
    id: '1', fullName: 'João Silva', birthDate: '1990-01-15',
    cpf: '529.982.247-25', gender: Gender.Male, zipCode: null,
    city: null, district: null, street: null, complement: null,
    status: StatusType.Active, createdAt: '2026-01-01', updatedAt: '2026-01-01'
  }
];

describe('PatientListComponent', () => {
  let component: PatientListComponent;
  let fixture: ComponentFixture<PatientListComponent>;
  let patientSpy: { getAll: ReturnType<typeof vi.fn>; inactivate: ReturnType<typeof vi.fn> };

  beforeEach(async () => {
    patientSpy = {
      getAll: vi.fn().mockReturnValue(of({ success: true, data: mockPatients, message: null, errors: null })),
      inactivate: vi.fn()
    };

    await TestBed.configureTestingModule({
      imports: [PatientListComponent],
      providers: [
        provideRouter([]),
        { provide: PatientService, useValue: patientSpy },
        { provide: NotificationService, useValue: { success: vi.fn(), error: vi.fn() } },
        { provide: DialogService, useValue: { open: vi.fn() } }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(PatientListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => expect(component).toBeTruthy());

  it('should load patients on init', () => {
    expect(patientSpy.getAll).toHaveBeenCalled();
    expect((component as unknown as { patients: () => unknown[] }).patients().length).toBe(1);
  });

  it('should display patient data in table', () => {
    const rows = fixture.nativeElement.querySelectorAll('tbody tr');
    expect(rows.length).toBe(1);
    expect((rows[0] as HTMLElement).textContent).toContain('João Silva');
  });

  it('should call getAll with fullName filter', () => {
    (component as unknown as { filterName: string }).filterName = 'João';
    (component as unknown as { load: () => void }).load();
    expect(patientSpy.getAll).toHaveBeenCalledWith(expect.objectContaining({ fullName: 'João' }));
  });

  it('clearFilters should reset all filters and reload', () => {
    (component as unknown as { filterName: string }).filterName = 'João';
    (component as unknown as { filterCpf: string }).filterCpf = '529';
    (component as unknown as { clearFilters: () => void }).clearFilters();
    expect((component as unknown as { filterName: string }).filterName).toBe('');
    expect(patientSpy.getAll).toHaveBeenCalledTimes(2);
  });
});
