import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TooltipOasisComponent } from './tooltip-oasis.component';

describe('TooltipOasisComponent', () => {
  let component: TooltipOasisComponent;
  let fixture: ComponentFixture<TooltipOasisComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TooltipOasisComponent]
    });
    fixture = TestBed.createComponent(TooltipOasisComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
