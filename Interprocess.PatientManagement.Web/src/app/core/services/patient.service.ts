import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Patient, CreatePatientRequest, UpdatePatientRequest, PatientFilter } from '../models/patient.model';
import { ApiResponse } from '../models/api-response.model';

@Injectable({ providedIn: 'root' })
export class PatientService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/patients`;

  getAll(filter?: PatientFilter): Observable<ApiResponse<Patient[]>> {
    let params = new HttpParams();
    if (filter?.fullName) params = params.set('fullName', filter.fullName);
    if (filter?.cpf) params = params.set('cpf', filter.cpf);
    if (filter?.status !== undefined && filter.status !== null) {
      params = params.set('status', filter.status.toString());
    }
    return this.http.get<ApiResponse<Patient[]>>(this.baseUrl, { params });
  }

  getById(id: string): Observable<ApiResponse<Patient>> {
    return this.http.get<ApiResponse<Patient>>(`${this.baseUrl}/${id}`);
  }

  create(request: CreatePatientRequest): Observable<ApiResponse<Patient>> {
    return this.http.post<ApiResponse<Patient>>(this.baseUrl, request);
  }

  update(id: string, request: UpdatePatientRequest): Observable<ApiResponse<Patient>> {
    return this.http.put<ApiResponse<Patient>>(`${this.baseUrl}/${id}`, request);
  }

  inactivate(id: string): Observable<ApiResponse<null>> {
    return this.http.patch<ApiResponse<null>>(`${this.baseUrl}/${id}/inactivate`, null);
  }
}
