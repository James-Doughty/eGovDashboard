import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentBrandComponent } from './payment-brand.component';

describe('PaymentBrandComponent', () => {
  let component: PaymentBrandComponent;
  let fixture: ComponentFixture<PaymentBrandComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [PaymentBrandComponent]
    });
    fixture = TestBed.createComponent(PaymentBrandComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
