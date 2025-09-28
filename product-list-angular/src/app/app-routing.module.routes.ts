import { NgModule } from "@angular/core";
import { Routes, RouterModule } from "@angular/router";
import { SplashScreenComponent } from "./screen/splash-screen/splash-screen.component";
import { HomeScreenComponent } from "./screen/home-screen/home-screen.component";

export const routes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'home', component: HomeScreenComponent },
  { path: '**', redirectTo: '/home' },
];


