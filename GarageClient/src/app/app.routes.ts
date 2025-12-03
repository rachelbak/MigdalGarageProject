import { Routes } from '@angular/router';
import { GarageDashboardComponent } from './components/garage-dashboard/garage-dashboard.component';

export const routes: Routes = [
    { path: '', component: GarageDashboardComponent },
    { path: '**', redirectTo: '' } // Fallback route
];