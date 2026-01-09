// import { Color } from './../../models/products/color.model';
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagingRequestModel } from '../models/PagingRequestModel.models';
// import { environment } from '../../../../environments/environment';
// import { PagingRequestModel } from '../../models/PagingRequestModel.models';
// import { Color } from '@core/models/product.model';

@Injectable({ providedIn: 'root' })
export class ClientService {
  private api = environment.baseWebApiUrl;
  private baseUrl = `${this.api}/client`;

  constructor(private http: HttpClient) {}

  getAll(input: PagingRequestModel) {
    return this.http.post<any>(`${this.baseUrl}/get-all`, input);
  }

  create(client: any): Observable<void> {
    debugger;
    return this.http.post<void>(`${this.baseUrl}/create`, client);
  }

  update(client: any): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/update/${client.id}`, client);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
