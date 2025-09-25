import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';

@Component({
  selector: 'app-splash-screen',
  imports: [CommonModule],
  templateUrl: './splash-screen.component.html',
  styleUrl: './splash-screen.component.scss',
})
export class SplashScreenComponent implements OnInit {
  showSplash = true;
  appName = 'Product List System';
progress = 0;

  ngOnInit() {
    this.simulateLoading();
  }

  simulateLoading() {
    const interval = setInterval(() => {
      this.progress += 10;
      if (this.progress >= 100) {
        clearInterval(interval);
        setTimeout(() => {
          this.showSplash = false;
        }, 500);
      }
    }, 300);
  }
}
