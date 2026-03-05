import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VoidCancelConfirmationComponent } from './void-cancel.component';

describe('VoidCancelConfirmationComponent', () => {
  let component: VoidCancelConfirmationComponent;
  let fixture: ComponentFixture<VoidCancelConfirmationComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [VoidCancelConfirmationComponent]
    });
    fixture = TestBed.createComponent(VoidCancelConfirmationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
