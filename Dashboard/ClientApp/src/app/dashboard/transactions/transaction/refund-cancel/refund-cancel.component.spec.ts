import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RefundCancelConfirmationComponent } from './refund-cancel.component';

describe('RefundCancelConfirmationComponent', () => {
  let component: RefundCancelConfirmationComponent;
  let fixture: ComponentFixture<RefundCancelConfirmationComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [RefundCancelConfirmationComponent]
    });
    fixture = TestBed.createComponent(RefundCancelConfirmationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
