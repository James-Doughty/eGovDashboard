import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TooltipStatusComponent } from './tooltip-status-history.component';

describe('TooltipStatusComponent', () => {
  let component: TooltipStatusComponent;
  let fixture: ComponentFixture<TooltipStatusComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TooltipStatusComponent]
    });
    fixture = TestBed.createComponent(TooltipStatusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
