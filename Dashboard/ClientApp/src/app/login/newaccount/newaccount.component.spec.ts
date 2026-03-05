import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NewAccountComponent } from './newaccount.component';

describe('NewaccountComponent', () => {
  let component: NewAccountComponent;
  let fixture: ComponentFixture<NewAccountComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [NewAccountComponent]
    });
    fixture = TestBed.createComponent(NewAccountComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
