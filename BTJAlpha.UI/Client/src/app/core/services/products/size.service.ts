// import { Injectable } from '@angular/core';
// import { HttpClient } from '@angular/common/http';
// import { Observable } from 'rxjs';
// import { environment } from '../../../../environments/environment';
// import { PagingRequestModel } from '../../models/PagingRequestModel.models';
// import { Size } from '../../models/products/size.model/size.model-module';

// @Injectable({
//   providedIn: 'root',
// })
// export class SizeService {
  
//     private api = environment.baseWebApiUrl;
//     private baseUrl = `${this.api}/size`;
  
//     constructor(private http: HttpClient) {}
  
//     getAll(input: PagingRequestModel) {
//       return this.http.post<any>(`${this.baseUrl}/get-all`, input);
//     }
  
//     create(size: Size): Observable<void> {
//       debugger;
//       return this.http.post<void>(`${this.baseUrl}/create`, size);
//     }
  
//     update(size: Size): Observable<void> {
//       return this.http.put<void>(`${this.baseUrl}/update/${size.id}`, size);
//     }
  
//     delete(id: number): Observable<void> {
//       return this.http.delete<void>(`${this.baseUrl}/${id}`);
//     }
// }
