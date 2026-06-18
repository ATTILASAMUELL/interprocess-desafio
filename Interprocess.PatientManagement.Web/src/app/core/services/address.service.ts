import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { AddressResult } from '../models/address.model';

@Injectable({ providedIn: 'root' })
export class AddressService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/address`;

  getByCep(cep: string): Observable<ApiResponse<AddressResult>> {
    const clean = cep.replace(/\D/g, '');
    return this.http.get<ApiResponse<AddressResult>>(`${this.baseUrl}/${clean}`);
  }
}
