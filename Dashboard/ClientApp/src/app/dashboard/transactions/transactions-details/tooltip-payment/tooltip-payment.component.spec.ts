import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TooltipPaymentComponent } from './tooltip-payment.component';

describe('TooltipPaymentComponent', () => {
  let component: TooltipPaymentComponent;
  let fixture: ComponentFixture<TooltipPaymentComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TooltipPaymentComponent]
    });
    fixture = TestBed.createComponent(TooltipPaymentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
