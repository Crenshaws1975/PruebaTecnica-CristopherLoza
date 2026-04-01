import { Routes } from '@angular/router';
import { PeliculaCrud } from './Components/pelicula-crud/pelicula-crud';
import { Dashboard } from './Components/dashboard/dashboard';
import { Salas } from './Components/salas/salas';
import { SalaPelicula } from './Components/sala-pelicula/sala-pelicula';
import { Login } from './Components/login/login';

export const routes: Routes = [
{
  path:'', component: Login
  },

  {
    path: 'peliculascrud', component: PeliculaCrud
  },

  {
    path:'dashboard', component:Dashboard
  },

  {
    path:'salas', component:Salas
  },
  {

    path:'sala_pelicula', component:SalaPelicula
  },
  {
    path: '**', redirectTo:''
  }


];
