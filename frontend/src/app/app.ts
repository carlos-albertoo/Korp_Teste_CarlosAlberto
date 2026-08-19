import { Component } from '@angular/core';
import { RouterOutlet, RouterLink } from '@angular/router'; 
import { MatToolbarModule } from '@angular/material/toolbar'; 
import { MatButtonModule } from '@angular/material/button'; 
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, MatToolbarModule, MatButtonModule, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  tituloPrincipal = 'Korp ERP';
  subtituloSistema = '- Sistema de Notas Fiscais';
  textoRodape = 'Projeto Técnico Korp ERP 2026';
  mobileMenuOpen = false;

  toggleMobileMenu(): void {
    this.mobileMenuOpen = !this.mobileMenuOpen;
  }
}