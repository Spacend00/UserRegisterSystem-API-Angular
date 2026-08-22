import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RegisterComponent } from "../../register/register/register.component";
import { LoginComponent } from '../../login/login.component';
import { UpdateComponent } from '../../update/update/update.component';
import { GetAllComponent } from '../../getAll/get-all/get-all.component';
import { SoftDeleteComponent } from '../../delete/soft-delete/soft-delete.component';

@Component({
  selector: 'app-card-slider',
  imports: [CommonModule, RegisterComponent, LoginComponent, UpdateComponent, GetAllComponent, SoftDeleteComponent],
  templateUrl: './card-slider.component.html',
  styleUrl: './card-slider.component.scss',
})
export class CardSliderComponent {
  activeIndex: number = 1;

  setActiveCard(index: number): void {
    this.activeIndex = index;
  }

  getCardClass(index: number): string{
    if(index === this.activeIndex) return 'active';
    if(index === this.activeIndex - 1) return 'prev';
    if(index === this.activeIndex + 1) return 'next';
    if(index < this.activeIndex - 1) return 'far-prev';
    return 'far-next';
  }
}
