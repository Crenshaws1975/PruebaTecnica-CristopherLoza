import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ServPeliculas } from '../../services/serv-peliculas';

@Component({
  selector: 'app-salas',
  imports: [FormsModule, CommonModule],
  templateUrl: './salas.html',
  styleUrl: './salas.css',
})
export class Salas implements OnInit {

  salas: any[] = [];

  ModelSala = {
    id_sala: 0,
    nombre: '',
    estado: true
  };

  isEdit = false;

  constructor(private servPeliculas: ServPeliculas) {}

  ngOnInit() {
    this.cargarSalas();
  }

  cargarSalas() {
    this.servPeliculas.getSalas().subscribe({
      next: (response: any) => {
        if (response?.success) {
          this.salas = response.data || [];
          console.log('Salas cargadas correctamente:', this.salas);
        } else {
          console.error('Error al cargar salas:', response?.message || 'Respuesta inválida del servidor');
          this.salas = [];
        }
      },
      error: (err) => {
        console.error('Error HTTP al cargar salas:', err);
        this.salas = [];
      }
    });
  }

  guardarSalas() {
    if (this.isEdit) {
      this.servPeliculas.actualizarSala(this.ModelSala.id_sala, this.ModelSala).subscribe({
        next: (response: any) => {
          if (response?.success) {
            alert('Sala actualizada correctamente');
            this.LimpiarFormulario();
            this.cargarSalas();
          } else {
            alert('Error: ' + (response.message || 'No se pudo actualizar'));
          }
        },
        error: (err) => {
          console.error(err);
          alert('Error al actualizar la sala');
        }
      });
    } else {
      this.servPeliculas.crearSala(this.ModelSala).subscribe({
        next: (response: any) => {
          if (response?.success) {
            alert('Sala creada correctamente');
            this.LimpiarFormulario();
            this.cargarSalas();
          } else {
            alert('Error: ' + (response.message || 'No se pudo crear'));
          }
        },
        error: (err) => {
          console.error(err);
          alert('Error al crear la sala');
        }
      });
    }
  }

  editarSala(sala: any) {
    this.ModelSala = { ...sala };
    this.isEdit = true;
  }

  eliminarSala(sala: any) {
    if (confirm('¿Deseas desactivar esta sala?')) {
      const data = { ...sala, estado: false };

      this.servPeliculas.actualizarSala(sala.id_sala, data).subscribe({
        next: (response: any) => {
          if (response?.success) {
            alert('Sala desactivada correctamente');
            this.cargarSalas();
          } else {
            alert('Error al desactivar la sala: ' + (response.message || 'Desconocido'));
          }
        },
        error: (err) => {
          console.error(err);
          alert('Error al desactivar la sala');
        }
      });
    }
  }

  LimpiarFormulario() {
    this.ModelSala = {
      id_sala: 0,
      nombre: '',
      estado: true
    };
    this.isEdit = false;
  }
}
