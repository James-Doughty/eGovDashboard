import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PasswordExpiredComponent } from './password-expired.component';

describe('PasswordExpiredComponent', () => {
  let component: PasswordExpiredComponent;
  let fixture: ComponentFixture<PasswordExpiredComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [PasswordExpiredComponent]
    });
    fixture = TestBed.createComponent(PasswordExpiredComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
