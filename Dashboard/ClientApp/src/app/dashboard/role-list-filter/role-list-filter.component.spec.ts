import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RoleListFilterComponent } from './role-list-filter.component';

describe('RoleListFilterComponent', () => {
  let component: RoleListFilterComponent;
  let fixture: ComponentFixture<RoleListFilterComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [RoleListFilterComponent]
    });
    fixture = TestBed.createComponent(RoleListFilterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
