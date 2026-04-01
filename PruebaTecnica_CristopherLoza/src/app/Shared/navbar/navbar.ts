import { Component, OnInit } from '@angular/core';
import { Router, NavigationEnd, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, CommonModule],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar implements OnInit {

  mostrarNavbar = true;
  username: string = '';     // ← Aquí declaramos la propiedad

  constructor(private router: Router) {}

  ngOnInit() {
    // Obtener el nombre del usuario guardado en el login
    this.username = localStorage.getItem('username') || 'Usuario';

    // Controlar cuándo mostrar el navbar
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: NavigationEnd) => {
      this.mostrarNavbar = event.urlAfterRedirects !== '' && event.urlAfterRedirects !== '/';
    });
  }

  logout() {
    localStorage.removeItem('username');
    this.router.navigate(['/']);   // Volver al login
  }
}
