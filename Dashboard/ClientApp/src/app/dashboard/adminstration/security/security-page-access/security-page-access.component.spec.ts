import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SecurityPageAccessComponent } from './security-page-access.component';

describe('SecurityPageAccessComponent', () => {
  let component: SecurityPageAccessComponent;
  let fixture: ComponentFixture<SecurityPageAccessComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [SecurityPageAccessComponent]
    });
    fixture = TestBed.createComponent(SecurityPageAccessComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
