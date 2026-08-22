import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SoftDeleteComponent } from './soft-delete.component';

describe('SoftDeleteComponent', () => {
  let component: SoftDeleteComponent;
  let fixture: ComponentFixture<SoftDeleteComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SoftDeleteComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(SoftDeleteComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
