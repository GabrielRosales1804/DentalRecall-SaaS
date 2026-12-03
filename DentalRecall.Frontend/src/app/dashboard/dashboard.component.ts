import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms'; // <-- Importante para el formulario

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule], // <-- Agregamos FormsModule
  template: `
    <div class="dashboard-container">
      <div class="header">
        <h2>Panel de la Clínica</h2>
        <button (click)="logout()" class="logout-btn">Cerrar Sesión</button>
      </div>

      <!-- FORMULARIO DE NUEVO PACIENTE -->
      <div class="card-form">
        <h3>Registrar Nuevo Paciente</h3>
        <form (ngSubmit)="onCreatePatient()" class="patient-form">
          <input type="text" [(ngModel)]="newPatient.name" name="name" placeholder="Nombre completo" required>
          <input type="text" [(ngModel)]="newPatient.phone" name="phone" placeholder="Teléfono" required>
          <input type="email" [(ngModel)]="newPatient.email" name="email" placeholder="Correo Electrónico">
          <button type="submit" class="btn-primary">Guardar Paciente</button>
        </form>
        <p *ngIf="message" class="message">{{ message }}</p>
      </div>
      
      <!-- TABLA DE PACIENTES -->
      <h3>Lista de Pacientes</h3>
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
    .header { display: flex; justify-content: space-between; align-items: center; border-bottom: 2px solid #eee; padding-bottom: 10px; margin-bottom: 20px;}
    
    /* Estilos del formulario */
    .card-form { background: #f9f9f9; padding: 20px; border-radius: 8px; border: 1px solid #e0e0e0; margin-bottom: 30px; }
    .patient-form { display: flex; gap: 10px; flex-wrap: wrap; }
    .patient-form input { padding: 10px; border: 1px solid #ccc; border-radius: 4px; flex: 1; min-width: 200px; }
    .btn-primary { background-color: #28a745; color: white; border: none; padding: 10px 20px; border-radius: 4px; cursor: pointer; font-weight: bold; }
    .btn-primary:hover { background-color: #218838; }
    .message { color: #28a745; font-weight: bold; margin-top: 10px; }

    /* Estilos de la tabla */
    table { width: 100%; border-collapse: collapse; margin-top: 10px; }
    th, td { border: 1px solid #ddd; padding: 10px; text-align: left; }
    th { background-color: #f4f4f4; }
    .logout-btn { background-color: #dc3545; color: white; padding: 8px 15px; border: none; border-radius: 4px; cursor: pointer; }
  `]
})
export class DashboardComponent implements OnInit {
  patients: any[] = [];

  // Objeto para el formulario
  newPatient = { name: '', phone: '', email: '' };
  message = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    private cdr: ChangeDetectorRef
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
        this.patients = res;
        this.cdr.detectChanges();
      },
      error: (err) => {
        if (err.status === 401) this.logout();
      }
    });
  }

  // Función para guardar el paciente
  onCreatePatient() {
    if (!this.newPatient.name || !this.newPatient.phone) {
      this.message = 'El nombre y el teléfono son obligatorios.';
      return;
    }

    this.authService.createPatient(this.newPatient).subscribe({
      next: (res) => {
        this.message = '¡Paciente guardado con éxito!';
        this.newPatient = { name: '', phone: '', email: '' }; // Limpiar formulario
        this.loadPatients(); // Recargar la tabla

        // Ocultar mensaje después de 3 segundos
        setTimeout(() => this.message = '', 3000);
      },
      error: (err) => {
        this.message = 'Error al guardar el paciente.';
        console.error(err);
      }
    });
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
