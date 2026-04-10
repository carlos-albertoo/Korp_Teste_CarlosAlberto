import { Routes } from '@angular/router';
import { ProdutosComponent } from './pages/produtos/produtos';
import { NotasFiscaisComponent } from './pages/notas-fiscais/notas-fiscais';

export const routes: Routes = [
  { path: 'produtos', component: ProdutosComponent },
  { path: 'notas', component: NotasFiscaisComponent },
  { path: '', redirectTo: '/produtos', pathMatch: 'full' }
];