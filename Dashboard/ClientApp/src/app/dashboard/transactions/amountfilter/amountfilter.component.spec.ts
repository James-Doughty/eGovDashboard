import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AmountfilterComponent } from './amountfilter.component';

describe('AmountfilterComponent', () => {
  let component: AmountfilterComponent;
  let fixture: ComponentFixture<AmountfilterComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [AmountfilterComponent]
    });
    fixture = TestBed.createComponent(AmountfilterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
