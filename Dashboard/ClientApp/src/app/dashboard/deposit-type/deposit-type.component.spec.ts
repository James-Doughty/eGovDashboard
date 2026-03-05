import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DepositTypeComponent } from './deposit-type.component';

describe('DepositTypeComponent', () => {
  let component: DepositTypeComponent;
  let fixture: ComponentFixture<DepositTypeComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [DepositTypeComponent]
    });
    fixture = TestBed.createComponent(DepositTypeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
