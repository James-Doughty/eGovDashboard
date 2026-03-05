import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PaymentBrandEditComponent } from './payment-brand-edit.component';

describe('PaymentBrandEditComponent', () => {
  let component: PaymentBrandEditComponent;
  let fixture: ComponentFixture<PaymentBrandEditComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [PaymentBrandEditComponent]
    });
    fixture = TestBed.createComponent(PaymentBrandEditComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
