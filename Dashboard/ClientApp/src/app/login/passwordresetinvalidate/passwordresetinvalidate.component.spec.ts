import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PasswordResetInvalidateComponent } from './passwordresetinvalidate.component';

describe('PasswordresetinvalidateComponent', () => {
  let component: PasswordResetInvalidateComponent;
  let fixture: ComponentFixture<PasswordResetInvalidateComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [PasswordResetInvalidateComponent]
    });
    fixture = TestBed.createComponent(PasswordResetInvalidateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
