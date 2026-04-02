import { Component, OnInit } from '@angular/core';
import { ServPeliculas } from '../../services/serv-peliculas';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-sala-pelicula',
  imports: [CommonModule, FormsModule],
  templateUrl: './sala-pelicula.html',
  styleUrl: './sala-pelicula.css',
})
export class SalaPelicula implements OnInit {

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

  constructor(private ServSala_pelicula: ServPeliculas) {}

  ngOnInit(): void {
    this.cargarPelis();
    this.cargarSalas();
    this.cargarAsignaciones();
  }

  cargarPelis() {
    this.ServSala_pelicula.getPeliculas().subscribe({
      next: (response: any) => {
        if (response?.success) {
          this.peliculas = (response.data || []).filter((p: any) => p.estado);
        } else {
          console.error('Error al cargar películas:', response?.message);
          this.peliculas = [];
        }
      },
      error: (err: any) => {
        console.error('Error HTTP al cargar películas:', err);
        this.peliculas = [];
      }
    });
  }

  cargarSalas() {
    this.ServSala_pelicula.getSalas().subscribe({
      next: (response: any) => {
        if (response?.success) {
          this.salas = (response.data || []).filter((s: any) => s.estado);
        } else {
          console.error('Error al cargar salas:', response?.message || 'Respuesta inválida del servidor');
          this.salas = [];
        }
      },
      error: (err: any) => {
        console.error('Error HTTP al cargar salas:', err);
        this.salas = [];
      }
    });
  }

  cargarAsignaciones() {
    this.ServSala_pelicula.getCartelera().subscribe({
      next: (response: any) => {
        if (response?.success) {
          this.asignaciones = response.data || [];
        } else {
          console.error('Error al cargar Asignaciones:', response?.message || 'Respuesta inválida del servidor');
          this.salas = [];
        }
      },
      error: (err: any) => {
        console.error('Error HTTP al cargar asignaciones:', err);
        this.asignaciones = [];
      }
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
    const idPelicula = Number(this.asignacionModel.id_pelicula);
    const idSala = Number(this.asignacionModel.id_sala);

    if (!idPelicula || idPelicula <= 0 ||
        !idSala || idSala <= 0 ||
        !this.asignacionModel.fecha_publicacion?.trim() ||
        !this.asignacionModel.fecha_fin?.trim()) {
      alert('Todos los campos son obligatorios');
      return;
    }

    if (this.isEdit) {
      this.ServSala_pelicula.actualizarCartelera(
        this.asignacionModel.id_pelicula_sala,
        this.asignacionModel
      ).subscribe({
        next: (response: any) => {
          if (response?.success) {
            alert('Asignación actualizada correctamente');
            this.cargarAsignaciones();
            this.LimpiarFormulario();
          } else {
            alert('Error: ' + (response.message || 'No se pudo actualizar'));
          }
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
        next: (response: any) => {
          if (response?.success) {
            alert('Asignación guardada correctamente');
            this.cargarAsignaciones();
            this.LimpiarFormulario();
          } else {
            alert('Error: ' + (response.message || 'No se pudo guardar'));
          }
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
      this.ServSala_pelicula.actualizarCartelera(
        asignacion.id_pelicula_sala,
        { ...asignacion, estado: false }
      ).subscribe({
        next: (response: any) => {
          if (response?.success) {
            this.cargarAsignaciones();
          } else {
            alert('Error al eliminar: ' + (response.message || 'Desconocido'));
          }
        },
        error: (err: any) => console.error(err)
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
