import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LoginMainComponent } from './login.component';

describe('LoginComponent', () => {
  let component: LoginMainComponent;
  let fixture: ComponentFixture<LoginMainComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [LoginMainComponent]
    });
    fixture = TestBed.createComponent(LoginMainComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
