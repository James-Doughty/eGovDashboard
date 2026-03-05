import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RefundConfirmationComponent } from './refund-confirmation.component';

describe('RefundConfirmationComponent', () => {
  let component: RefundConfirmationComponent;
  let fixture: ComponentFixture<RefundConfirmationComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [RefundConfirmationComponent]
    });
    fixture = TestBed.createComponent(RefundConfirmationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
