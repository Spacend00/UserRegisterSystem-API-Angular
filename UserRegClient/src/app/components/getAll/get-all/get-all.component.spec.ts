import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GetAllComponent } from './get-all.component';

describe('GetAllComponent', () => {
  let component: GetAllComponent;
  let fixture: ComponentFixture<GetAllComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GetAllComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(GetAllComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
