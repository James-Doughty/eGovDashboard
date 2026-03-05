import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DynamicConfigurationSettingComponent } from './dynamic-configuration-setting.component';

describe('DynamicConfigurationSettingComponent', () => {
  let component: DynamicConfigurationSettingComponent;
  let fixture: ComponentFixture<DynamicConfigurationSettingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DynamicConfigurationSettingComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DynamicConfigurationSettingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
