import { Routes } from '@angular/router';
import { MicroondasComponent } from './components/microondas/microondas.component';
import { LoginComponent } from './login/login.component';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
    { path: 'login', component: LoginComponent },
    { path: '', component: MicroondasComponent, canActivate: [authGuard] },
    { path: '**', redirectTo: '' }
];
