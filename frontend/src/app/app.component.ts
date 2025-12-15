import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `
    <div style="display: flex; justify-content: center; padding-top: 50px;">
      <router-outlet></router-outlet>
    </div>
  `
})
export class AppComponent { }