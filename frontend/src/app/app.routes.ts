import { Routes } from '@angular/router';
import { LookupPage } from './lookup/lookup-page';

export const routes: Routes = [
  { path: '', component: LookupPage },
  { path: '**', redirectTo: '' },
];
