import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ServPeliculas } from '../../services/serv-peliculas';


@Component({
  selector: 'app-pelicula-crud',
  imports: [FormsModule,CommonModule],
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
    next: (data) => {
      this.peliculas = data;
      console.log('Peliculas:', this.peliculas);
    },
    error: (err) => console.error(err)
  });
}

guardarPelicula() {
    if(this.isEdit) {
      this.servPelicula.actualizarPelicula(this.peliculaModel.id_pelicula, this.peliculaModel).subscribe({
        next: () => {
          alert('Película actualizada');
          this.LimpiarFormulario();
          this.cargarPeliculas();
        }
      });
    } else {

      this.servPelicula.crearPelicula(this.peliculaModel).subscribe({
        next: () => {
          alert('Película creada');
          this.LimpiarFormulario();
          this.cargarPeliculas();
        }
      });
    }
  }

  editarPelicula(pelicula: any) {
    this.peliculaModel = { ...pelicula };
    this.isEdit = true;
  }

  eliminarPelicula(pelicula: any) {
    if(confirm(`¿Seguro que quieres eliminar "${pelicula.nombre}"?`)) {
      this.servPelicula.actualizarPelicula(pelicula.id_pelicula, { ...pelicula, estado: false }).subscribe({
        next: () => this.cargarPeliculas()
      });
    }
  }


  LimpiarFormulario() {
    this.peliculaModel = { id_pelicula: 0, nombre: '', duracion: 0, estado: true };
    this.isEdit = false;
  }
}
