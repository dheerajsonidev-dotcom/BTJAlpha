// import { HttpClient, HttpParams } from '@angular/common/http';
// import { Injectable, inject } from '@angular/core';
// import { environment } from '../../../environments/environment';

// @Injectable({
//   providedIn: 'root',
// })
// export class UserService {
//   private http = inject(HttpClient);
//   private baseUrl = environment.baseWebApiUrl + '/user';

//   // 📌 1. Get Paginated + Sorted + Filtered Users
//   getAllUsers(payload: any) {
//     return this.http.post(`${this.baseUrl}/get-all`, payload);
//   }

//   // 📌 2. Get User by Id
//   getUserById(id: string) {
//     return this.http.get(`${this.baseUrl}/${id}`);
//   }
// }
