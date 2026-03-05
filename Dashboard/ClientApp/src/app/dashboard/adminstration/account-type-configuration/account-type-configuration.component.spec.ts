import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AccountTypeConfigurationComponent } from './account-type-configuration.component';

describe('AccountTypeConfigurationComponent', () => {
  let component: AccountTypeConfigurationComponent;
  let fixture: ComponentFixture<AccountTypeConfigurationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountTypeConfigurationComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AccountTypeConfigurationComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
