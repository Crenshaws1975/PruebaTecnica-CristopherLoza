import { Component, OnInit } from '@angular/core';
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

  constructor(private ServPeliculas: ServPeliculas) {}

  ngOnInit(): void {
    this.cargarContadores();
  }

  cargarContadores() {
    this.ServPeliculas.getSalas().subscribe({
      next: (response: any) => {
        if (response?.success) {
          const salas = response.data || [];

          this.SalasTotales = salas.length;
          this.SalasDisponibles = salas.filter(
            (s: any) => s.estado === true || s.estado === 1
          ).length;

          console.log('Salas cargadas en dashboard:', salas);
        } else {
          console.error('Error al cargar salas:', response?.message || 'Respuesta inválida');
          this.SalasTotales = 0;
          this.SalasDisponibles = 0;
        }
      },
      error: (err) => {
        console.error('Error HTTP al cargar salas:', err);
        this.SalasTotales = 0;
        this.SalasDisponibles = 0;
      }
    });


    this.ServPeliculas.getPeliculas().subscribe({
      next: (response: any) => {
        if (response?.success) {
          const peliculas = response.data || [];
          this.TotalPeliculas = peliculas.length;
          console.log('Películas cargadas en dashboard:', peliculas);
        } else {
          console.error('Error al cargar películas:', response?.message || 'Respuesta inválida');
          this.TotalPeliculas = 0;
        }
      },
      error: (err) => {
        console.error('Error HTTP al cargar películas:', err);
        this.TotalPeliculas = 0;
      }
    });
  }
}
