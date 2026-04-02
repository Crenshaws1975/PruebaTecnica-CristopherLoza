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
  username: string = '';

  constructor(private router: Router) {}

  ngOnInit() {
    this.username = localStorage.getItem('username') || 'Usuario';

    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: NavigationEnd) => {
      this.mostrarNavbar = event.urlAfterRedirects !== '' && event.urlAfterRedirects !== '/';
    });
  }

  logout() {
    localStorage.removeItem('username');
    this.router.navigate(['/']);   // Para volver al login le puse :)
  }
}
