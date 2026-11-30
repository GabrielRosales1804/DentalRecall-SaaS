import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="dashboard-container">
      <div class="header">
        <h2>Panel de la Clínica</h2>
        <button (click)="logout()" class="logout-btn">Cerrar Sesión</button>
      </div>
      
      <h3>Pacientes</h3>
      <table>
        <thead>
          <tr>
            <th>Nombre</th>
            <th>Teléfono</th>
            <th>Email</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let p of patients">
            <td>{{ p.name }}</td>
            <td>{{ p.phone }}</td>
            <td>{{ p.email }}</td>
          </tr>
          <tr *ngIf="patients.length === 0">
            <td colspan="3">No hay pacientes registrados aún.</td>
          </tr>
        </tbody>
      </table>
    </div>
  `,
  styles: [`
    .dashboard-container { width: 80%; margin: 40px auto; font-family: sans-serif; }
    .header { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #eee; padding-bottom: 10px; }
    table { width: 100%; border-collapse: collapse; margin-top: 20px; }
    th, td { border: 1px solid #ddd; padding: 10px; text-align: left; }
    th { background-color: #f4f4f4; }
    .logout-btn { background-color: #dc3545; color: white; padding: 8px 15px; border: none; border-radius: 4px; cursor: pointer; }
  `]
})
export class DashboardComponent implements OnInit {
  patients: any[] = [];

  constructor(
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef // <-- Importante para forzar la actualización visual
  ) { }

  ngOnInit() {
    if (!this.authService.getToken()) {
      this.router.navigate(['/login']);
      return;
    }
    this.loadPatients();
  }

  loadPatients() {
    this.authService.getPatients().subscribe({
      next: (res) => {
        console.log("Datos recibidos:", res); // Para ver en consola que llegan
        this.patients = res;
        this.cdr.detectChanges(); // <-- Fuerza a Angular a pintar la tabla
      },
      error: (err) => {
        console.error("Error:", err);
        if (err.status === 401) this.logout();
      }
    });
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
