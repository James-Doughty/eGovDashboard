import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DisputeConfirmationComponent } from './dispute-confirmation.component';

describe('DisputeConfirmationComponent', () => {
  let component: DisputeConfirmationComponent;
  let fixture: ComponentFixture<DisputeConfirmationComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [DisputeConfirmationComponent]
    });
    fixture = TestBed.createComponent(DisputeConfirmationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
