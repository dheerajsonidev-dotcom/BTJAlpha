// import { Color } from './../../models/products/color.model';
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PagingRequestModel, PDFmodel } from '../models/PagingRequestModel.models';
// import { environment } from '../../../../environments/environment';
// import { PagingRequestModel } from '../../models/PagingRequestModel.models';
// import { Color } from '@core/models/product.model';

@Injectable({ providedIn: 'root' })
export class SalarySlipService {
  private api = environment.baseWebApiUrl;
  private baseUrl = `${this.api}/salarySlip`;

  constructor(private http: HttpClient) {}

  getAll(input: PagingRequestModel) {
    return this.http.post<any>(`${this.baseUrl}/get-all`, input);
  }

  create(leads: any): Observable<void> {
    debugger;
    return this.http.post<void>(`${this.baseUrl}/create`, leads);
  }

  update(leads: any): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/update/${leads.id}`, leads);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

//   download(values: PDFmodel) {
//   return this.http.post(`${this.baseUrl}/download`,values,{ responseType: 'blob' }
//   );
// }

}
