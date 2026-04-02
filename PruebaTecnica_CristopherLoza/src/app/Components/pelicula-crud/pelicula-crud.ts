import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ServPeliculas } from '../../services/serv-peliculas';

@Component({
  selector: 'app-pelicula-crud',
  imports: [FormsModule, CommonModule],
  templateUrl: './pelicula-crud.html',
  styleUrl: './pelicula-crud.css',
})

export class PeliculaCrud implements OnInit {

  peliculas: any[] = [];
  peliculaModel = {
    id_pelicula: 0,
    nombre: '',
    duracion: 0,
    estado: true
  };
  isEdit: boolean = false;

  constructor(private servPelicula: ServPeliculas) {}

  ngOnInit(): void {
    this.cargarPeliculas();
  }

  cargarPeliculas() {
    this.servPelicula.getPeliculas().subscribe({
      next: (response: any) => {
        if (response.success) {
          this.peliculas = response.data || [];
          console.log('Peliculas cargadas correctamente:', this.peliculas);
        } else {
          console.error('Error del backend:', response.message || response.error);
          alert('Error al cargar las películas: ' + (response.message || 'Desconocido'));
        }
      },
      error: (err) => {
        console.error('Error HTTP:', err);
        alert('Error de conexión con el servidor');
      }
    });
  }

  guardarPelicula() {
    if (this.isEdit) {
      this.servPelicula.actualizarPelicula(this.peliculaModel.id_pelicula, this.peliculaModel).subscribe({
        next: (response: any) => {
          if (response.success) {
            alert('Película actualizada correctamente');
            this.LimpiarFormulario();
            this.cargarPeliculas();
          } else {
            alert('Error: ' + (response.message || 'No se pudo actualizar'));
          }
        },
        error: (err) => {
          console.error(err);
          alert('Error al actualizar la película');
        }
      });
    } else {
      this.servPelicula.crearPelicula(this.peliculaModel).subscribe({
        next: (response: any) => {
          if (response.success) {
            alert('Película creada correctamente');
            this.LimpiarFormulario();
            this.cargarPeliculas();
          } else {
            alert('Error: ' + (response.message || 'No se pudo crear'));
          }
        },
        error: (err) => {
          console.error(err);
          alert('Error al crear la película');
        }
      });
    }
  }

  editarPelicula(pelicula: any) {
    this.peliculaModel = { ...pelicula };
    this.isEdit = true;
  }

  eliminarPelicula(pelicula: any) {
    if (confirm(`¿Seguro que quieres eliminar "${pelicula.nombre}"?`)) {
      this.servPelicula.actualizarPelicula(pelicula.id_pelicula, {
        ...pelicula,
        estado: false
      }).subscribe({
        next: (response: any) => {
          if (response.success) {
            alert('Película eliminada correctamente');
            this.cargarPeliculas();
          } else {
            alert('Error al eliminar: ' + (response.message || 'Desconocido'));
          }
        },
        error: (err) => {
          console.error(err);
          alert('Error al eliminar la película');
        }
      });
    }
  }

  LimpiarFormulario() {
    this.peliculaModel = {
      id_pelicula: 0,
      nombre: '',
      duracion: 0,
      estado: true
    };
    this.isEdit = false;
  }
}
