import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MassRefundVoidComponent } from './mass-refund-void.component';

describe('MassRefundVoidComponent', () => {
  let component: MassRefundVoidComponent;
  let fixture: ComponentFixture<MassRefundVoidComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [MassRefundVoidComponent]
    });
    fixture = TestBed.createComponent(MassRefundVoidComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
