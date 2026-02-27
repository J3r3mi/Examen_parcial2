import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Menu {
  menu_id: number;
  nombre: string;
  descripcion: string;
  precio: number;
  disponible: boolean;
}

@Injectable({
  providedIn: 'root'
})
export class MenuService {

  private apiUrl = 'https://localhost:7173/api/menus'; 

  constructor(private http: HttpClient) { }

  getMenus(): Observable<Menu[]> {
    return this.http.get<Menu[]>(this.apiUrl);
  }
}