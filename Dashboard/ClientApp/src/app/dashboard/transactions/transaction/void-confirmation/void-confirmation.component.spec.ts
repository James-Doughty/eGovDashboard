import { ComponentFixture, TestBed } from '@angular/core/testing';

import { VoidConfirmationComponent } from './void-confirmation.component';

describe('VoidConfirmationComponent', () => {
  let component: VoidConfirmationComponent;
  let fixture: ComponentFixture<VoidConfirmationComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [VoidConfirmationComponent]
    });
    fixture = TestBed.createComponent(VoidConfirmationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
