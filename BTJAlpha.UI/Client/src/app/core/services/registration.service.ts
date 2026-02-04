// import { Color } from './../../models/products/color.model';
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagingRequestModel } from '../models/PagingRequestModel.models';
import { Project } from '../models/client.model';
// import { environment } from '../../../../environments/environment';
// import { PagingRequestModel } from '../../models/PagingRequestModel.models';
// import { Color } from '@core/models/product.model';

@Injectable({ providedIn: 'root' })
export class RegistrationService {
  private api = environment.baseWebApiUrl;
  private baseUrl = `${this.api}/registration`;

  constructor(private http: HttpClient) {}

  getAll(input: PagingRequestModel) {
    return this.http.post<any>(`${this.baseUrl}/get-all`, input);
  }

  create(student: any): Observable<void> {
    debugger;
    return this.http.post<void>(`${this.baseUrl}/create`, student);
  }

  update(student: any): Observable<void> {
    debugger
    return this.http.put<void>(`${this.baseUrl}/update/${student.id}`, student);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
