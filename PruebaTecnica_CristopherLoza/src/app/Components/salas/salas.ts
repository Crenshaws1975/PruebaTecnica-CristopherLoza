import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ServPeliculas } from '../../services/serv-peliculas';

@Component({
  selector: 'app-salas',
  imports: [FormsModule,CommonModule],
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

  constructor(private servPeliculas:ServPeliculas){}
    ngOnInit() {
    this.cargarSalas();
  }
  cargarSalas() {
    this.servPeliculas.getSalas().subscribe((data)=>{
      this.salas =data;
    });
  }
  guardarSalas() {
    if(this.isEdit) {
      this.servPeliculas.actualizarSala(this.ModelSala.id_sala, this.ModelSala).subscribe({
        next: () => {
          alert('Sala guardada');
          this.LimpiarFormulario();
          this.cargaSalas();
        }
      });
    } else {

      this.servPeliculas.crearSala(this.ModelSala).subscribe({
        next: () => {
          alert('Sala creada');
          this.LimpiarFormulario();
          this.cargaSalas();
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

    this.servPeliculas.actualizarSala(sala.id_sala, data)
      .subscribe(() => {
        this.cargaSalas();
      });
  }
}


  cargaSalas() {
    this.servPeliculas.getSalas().subscribe((data) => {
      this.salas = data;
    });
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
