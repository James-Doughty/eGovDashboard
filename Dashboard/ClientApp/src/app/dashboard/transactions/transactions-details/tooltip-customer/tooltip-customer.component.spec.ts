import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TooltipCustomerComponent } from './tooltip-customer.component';

describe('TooltipCustomerComponent', () => {
  let component: TooltipCustomerComponent;
  let fixture: ComponentFixture<TooltipCustomerComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TooltipCustomerComponent]
    });
    fixture = TestBed.createComponent(TooltipCustomerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
