import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ProfilePaymentMerchantTerminalComponent } from './profile-payment-merchant-terminal.component';

describe('ProfilePaymentMerchantTerminalComponent', () => {
  let component: ProfilePaymentMerchantTerminalComponent;
  let fixture: ComponentFixture<ProfilePaymentMerchantTerminalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProfilePaymentMerchantTerminalComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ProfilePaymentMerchantTerminalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
