import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStatusListFilterComponent } from './user-status-list-filter.component';

describe('StatusListFilterComponent', () => {
  let component: UserStatusListFilterComponent;
  let fixture: ComponentFixture<UserStatusListFilterComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [UserStatusListFilterComponent]
    });
    fixture = TestBed.createComponent(UserStatusListFilterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
