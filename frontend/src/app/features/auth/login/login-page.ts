import { Component, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  LucideArrowLeft,
  LucideArrowRight,
  LucideDumbbell,
  LucideEye,
  LucideEyeOff,
  LucideLockKeyhole,
  LucideMail,
} from '@lucide/angular';

@Component({
  imports: [
    RouterLink,
    LucideArrowLeft,
    LucideArrowRight,
    LucideDumbbell,
    LucideEye,
    LucideEyeOff,
    LucideLockKeyhole,
    LucideMail,
  ],
  selector: 'app-login-page',
  templateUrl: './login-page.html',
})
export class LoginPage {
  protected readonly passwordVisible = signal(false);
  protected readonly demoMessage = signal('');

  protected togglePasswordVisibility(): void {
    this.passwordVisible.update((isVisible) => !isVisible);
  }

  protected showRecoveryNotice(): void {
    this.demoMessage.set('La recuperación de contraseña aún no está disponible en esta versión de prueba.');
  }

  protected submitDemo(event: SubmitEvent): void {
    event.preventDefault();
    this.demoMessage.set('Vista de prueba: el acceso aún no valida credenciales.');
  }
}
