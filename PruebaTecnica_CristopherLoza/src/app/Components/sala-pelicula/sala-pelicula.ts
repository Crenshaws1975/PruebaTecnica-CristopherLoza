import { Component, OnInit } from '@angular/core';
import { ServPeliculas } from '../../services/serv-peliculas';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-sala-pelicula',
  imports: [CommonModule,FormsModule],
  templateUrl: './sala-pelicula.html',
  styleUrl: './sala-pelicula.css',
})
export class SalaPelicula implements OnInit{
  peliculas: any[] = [];
  salas: any[] = [];
  asignaciones: any[] = [];

  asignacionModel: any = {
    id_pelicula_sala: 0,
    id_pelicula: 0,
    id_sala: 0,
    fecha_publicacion: '',
    fecha_fin: '',
    estado: true
  };

  isEdit: boolean = false;
  constructor(private ServSala_pelicula: ServPeliculas){}

  ngOnInit(): void {
    this.cargarPelis();
    this.cargarSalas();
    this.cargarAsignaciones();
  }
  cargarPelis() {
    this.ServSala_pelicula.getPeliculas().subscribe({
      next: (data: any) => this.peliculas = data.filter((p: any) => p.estado),
      error: (err: any) => console.error(err)
    });
  }
  cargarAsignaciones() {
    this.ServSala_pelicula.getCartelera().subscribe({
      next: (data: any) => this.asignaciones = data,
      error: (err: any) => console.error(err)
    });
  }

  cargarSalas() {
    this.ServSala_pelicula.getSalas().subscribe({
      next: (data: any) => this.salas = data.filter((s: any) => s.estado),
      error: (err: any) => console.error(err)
    });
  }

getPeliculaNombre(id: number): string {
  const peli = this.peliculas.find(p => p.id_pelicula === id);
  return peli ? peli.nombre : 'N/A';
}
getSalaNombre(id: number): string {
  const sala = this.salas.find(s => s.id_sala === id);
  return sala ? sala.nombre : 'N/A';
}

  guardarAsignacion() {
  // Convertimos a número para evitar problemas de tipo string
  const idPelicula = Number(this.asignacionModel.id_pelicula);
  const idSala = Number(this.asignacionModel.id_sala);

  // Validación más robusta
  if (
    !idPelicula || idPelicula <= 0 ||
    !idSala || idSala <= 0 ||
    !this.asignacionModel.fecha_publicacion?.trim() ||
    !this.asignacionModel.fecha_fin?.trim()
  ) {
    alert('Todos los campos son obligatorios');
    return;
  }

  if (this.isEdit) {
    this.ServSala_pelicula.actualizarCartelera(
      this.asignacionModel.id_pelicula_sala,
      this.asignacionModel
    ).subscribe({
      next: () => {
        alert('Asignación actualizada correctamente');
        this.cargarAsignaciones();
        this.LimpiarFormulario();
      },
      error: (err: any) => {
        console.error(err);
        alert('Error al actualizar la asignación');
      }
    });
  } else {
    const nuevaAsignacion = {
      id_pelicula: idPelicula,
      id_sala: idSala,
      fecha_publicacion: this.asignacionModel.fecha_publicacion,
      fecha_fin: this.asignacionModel.fecha_fin,
      estado: true
    };

    this.ServSala_pelicula.crearCartelera(nuevaAsignacion).subscribe({
      next: () => {
        alert('Asignación guardada correctamente');
        this.cargarAsignaciones();
        this.LimpiarFormulario();
      },
      error: (err: any) => {
        console.error(err);
        alert('Error al guardar la asignación');
      }
    });
  }
}

  editarAsignacion(asignacion: any) {
    this.asignacionModel = { ...asignacion };
    this.isEdit = true;
  }

  eliminarAsignacion(asignacion: any) {
    if (confirm(`¿Seguro que quieres eliminar esta asignación?`)) {
      this.ServSala_pelicula.actualizarCartelera(asignacion.id_pelicula_sala, { ...asignacion, estado: false }).subscribe({
        next: () => this.cargarAsignaciones()
      });
    }
  }

  LimpiarFormulario() {
    this.asignacionModel = {
      id_pelicula_sala: 0,
      id_pelicula: 0,
      id_sala: 0,
      fecha_publicacion: '',
      fecha_fin: '',
      estado: true
    };
    this.isEdit = false;
  }
  }




