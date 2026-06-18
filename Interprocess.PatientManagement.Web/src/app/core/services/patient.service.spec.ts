import { TestBed } from '@angular/core/testing';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideHttpClient } from '@angular/common/http';
import { PatientService } from './patient.service';
import { environment } from '../../../environments/environment';
import { StatusType, Gender } from '../models/patient.model';

describe('PatientService', () => {
  let service: PatientService;
  let http: HttpTestingController;

  const mockPatient = {
    id: '00000000-0000-0000-0000-000000000001',
    fullName: 'João Silva', birthDate: '1990-01-15', cpf: '529.982.247-25',
    gender: Gender.Male, zipCode: null, city: null, district: null, street: null, complement: null,
    status: StatusType.Active, createdAt: '2026-01-01T00:00:00Z', updatedAt: '2026-01-01T00:00:00Z'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(PatientService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('should be created', () => expect(service).toBeTruthy());

  it('getAll should call GET /patients', () => {
    service.getAll().subscribe(res => expect(res.data).toEqual([mockPatient]));
    const req = http.expectOne(`${environment.apiUrl}/patients`);
    expect(req.request.method).toBe('GET');
    req.flush({ success: true, data: [mockPatient], message: null, errors: null });
  });

  it('getAll should send filter params', () => {
    service.getAll({ fullName: 'João', status: StatusType.Active }).subscribe();
    const req = http.expectOne(r => r.url === `${environment.apiUrl}/patients`);
    expect(req.request.params.get('fullName')).toBe('João');
    expect(req.request.params.get('status')).toBe('1');
    req.flush({ success: true, data: [], message: null, errors: null });
  });

  it('create should call POST /patients', () => {
    const payload = {
      fullName: 'Maria', birthDate: '1985-06-10', cpf: '111.444.777-35',
      gender: Gender.Female, zipCode: null, city: null, district: null,
      street: null, complement: null, status: StatusType.Active
    };
    service.create(payload).subscribe(res => expect(res.success).toBe(true));
    const req = http.expectOne(`${environment.apiUrl}/patients`);
    expect(req.request.method).toBe('POST');
    req.flush({ success: true, data: mockPatient, message: null, errors: null });
  });

  it('inactivate should call PATCH /patients/{id}/inactivate', () => {
    const id = '00000000-0000-0000-0000-000000000001';
    service.inactivate(id).subscribe(res => expect(res.success).toBe(true));
    const req = http.expectOne(`${environment.apiUrl}/patients/${id}/inactivate`);
    expect(req.request.method).toBe('PATCH');
    req.flush({ success: true, data: null, message: 'Paciente inativado.', errors: null });
  });
});
