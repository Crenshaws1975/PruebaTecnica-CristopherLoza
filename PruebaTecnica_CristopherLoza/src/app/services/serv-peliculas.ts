import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ServPeliculas {
  private peliculasUrl = 'http://localhost:5098/api/peliculas'
  private salacineUrl = 'http://localhost:5098/api/sala_cine'
  private carteleracineUrl = 'http://localhost:5098/api/pelicula_sala_cine'

  constructor(private http: HttpClient) {}
// PELICULAS
  getPeliculas(): Observable<any> {
    return this.http.get(this.peliculasUrl);
  }

  getPelicula(id: number): Observable<any> {
    return this.http.get(`${this.peliculasUrl}/${id}`);
  }

  crearPelicula(data: any): Observable<any> {
    return this.http.post(this.peliculasUrl, data);
  }

  actualizarPelicula(id: number, data: any): Observable<any> {
    return this.http.put(`${this.peliculasUrl}/${id}`, data);
  }

  eliminarPelicula(id: number): Observable<any> {
    return this.http.delete(`${this.peliculasUrl}/${id}`);
  }


//SALAS
getSalas(): Observable<any> {
 return this.http.get(this.salacineUrl);
}

getSala(id: number): Observable<any> {
    return this.http.get(`${this.salacineUrl}/${id}`);
    }

crearSala(data: any): Observable<any> {
return this.http.post(this.salacineUrl, data);
 }

 actualizarSala(id: number, data: any): Observable<any> {
return this.http.put(`${this.salacineUrl}/${id}`, data);
}

eliminarSala(id: number): Observable<any> {
  return this.http.delete(`${this.salacineUrl}/${id}`);
 }



//SALA-PELICULAS
   getCartelera(): Observable<any> {
    return this.http.get(this.carteleracineUrl);
   }

  getCarteleraById(id: number): Observable<any> {
    return this.http.get(`${this.carteleracineUrl}/${id}`);
  }

 crearCartelera(data: any): Observable<any> {
  return this.http.post(this.carteleracineUrl, data);
  }

  actualizarCartelera(id: number, data: any): Observable<any> {
  return this.http.put(`${this.carteleracineUrl}/${id}`, data);
  }

  eliminarCartelera(id: number): Observable<any> {
  return this.http.delete(`${this.carteleracineUrl}/${id}`);
 }

}
