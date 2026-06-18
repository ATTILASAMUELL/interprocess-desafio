import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Attendance, CreateAttendanceRequest, UpdateAttendanceRequest, AttendanceFilter } from '../models/attendance.model';
import { ApiResponse } from '../models/api-response.model';

@Injectable({ providedIn: 'root' })
export class AttendanceService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/attendances`;

  getAll(filter?: AttendanceFilter): Observable<ApiResponse<Attendance[]>> {
    let params = new HttpParams();
    if (filter?.patientId) params = params.set('patientId', filter.patientId);
    if (filter?.status !== undefined && filter.status !== null) {
      params = params.set('status', filter.status.toString());
    }
    if (filter?.startDate) params = params.set('startDate', filter.startDate);
    if (filter?.endDate) params = params.set('endDate', filter.endDate);
    return this.http.get<ApiResponse<Attendance[]>>(this.baseUrl, { params });
  }

  getById(id: string): Observable<ApiResponse<Attendance>> {
    return this.http.get<ApiResponse<Attendance>>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateAttendanceRequest): Observable<ApiResponse<Attendance>> {
    return this.http.post<ApiResponse<Attendance>>(this.baseUrl, request);
  }

  update(id: string, request: UpdateAttendanceRequest): Observable<ApiResponse<Attendance>> {
    return this.http.put<ApiResponse<Attendance>>(`${this.baseUrl}/${id}`, request);
  }

  inactivate(id: string): Observable<ApiResponse<null>> {
    return this.http.patch<ApiResponse<null>>(`${this.baseUrl}/${id}/inactivate`, null);
  }
}
