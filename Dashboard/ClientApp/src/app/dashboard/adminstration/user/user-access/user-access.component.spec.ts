import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserAccess } from './user-access.component';

describe('UserAccessComponentComponent', () => {
  let component: UserAccess;
  let fixture: ComponentFixture<UserAccess>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [UserAccess]
    });
    fixture = TestBed.createComponent(UserAccess);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
