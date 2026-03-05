import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TooltipPaymentSplitComponent } from './tooltip-payment-split.component';

describe('TooltipPaymentSplitComponent', () => {
  let component: TooltipPaymentSplitComponent;
  let fixture: ComponentFixture<TooltipPaymentSplitComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TooltipPaymentSplitComponent]
    });
    fixture = TestBed.createComponent(TooltipPaymentSplitComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
