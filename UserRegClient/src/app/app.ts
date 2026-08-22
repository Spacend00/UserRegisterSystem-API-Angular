import { Component, signal } from '@angular/core';
import { CardSliderComponent } from './components/UI/card-slider/card-slider.component';

@Component({
  selector: 'app-root',
  imports: [ CardSliderComponent],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  protected readonly title = signal('UserRegClient');
}
