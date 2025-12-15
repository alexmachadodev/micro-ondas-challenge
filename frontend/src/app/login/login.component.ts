import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../environments/environment';

@Component({
    selector: 'app-login',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './login.component.html',
    styleUrl: './login.component.scss'
})
export class LoginComponent {
    usuario = '';
    senha = '';
    error = '';
    isLoading = false;

    private http = inject(HttpClient);
    private router = inject(Router);

    login() {
        this.isLoading = true;
        this.error = '';

        const body = { nomeUsuario: this.usuario, senha: this.senha };

        this.http.post<{ token: string }>(`${environment.apiUrl}/auth/login`, body)
            .subscribe({
                next: (res) => {
                    localStorage.setItem('token', res.token);
                    this.router.navigate(['/']);
                },
                error: (err) => {
                    this.isLoading = false;
                    if (err.error && err.error.error) {
                        this.error = err.error.error;
                    } else {
                        this.error = 'Falha no login. Verifique suas credenciais.';
                    }
                }
            });
    }
}
