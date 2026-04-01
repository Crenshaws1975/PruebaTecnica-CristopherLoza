import { Component, OnInit } from '@angular/core';
import { Navbar } from '../../Shared/navbar/navbar';
import { ServPeliculas } from '../../services/serv-peliculas';


@Component({
  selector: 'app-dashboard',
  imports: [],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard implements OnInit {

  SalasTotales: number = 0;
  SalasDisponibles: number = 0;
  TotalPeliculas: number = 0;

  constructor(private ServPeliculas:ServPeliculas){}


  ngOnInit(): void {
    this.cargarContadores();
  }

  cargarContadores() {
    this.ServPeliculas.getSalas().subscribe({
      next: (response: any) => {
        const salas = response.$values ?? response;

        this.SalasTotales = salas.length;
        this.SalasDisponibles = salas.filter(
          (s: any) => s.estado === true || s.estado === 1
        ).length;
      },
      error: (err) => console.error('Error al cargar salas', err)
    });

    this.ServPeliculas.getPeliculas().subscribe({
      next: (response: any) => {
        const peliculas = response.$values ?? response;
        this.TotalPeliculas = peliculas.length;
      },
      error: (err) => console.error('Error al cargar películas', err)
    });


  }
}
