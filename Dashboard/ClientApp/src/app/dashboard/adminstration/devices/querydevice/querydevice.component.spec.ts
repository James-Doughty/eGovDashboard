import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QueryDeviceComponent } from './querydevice.component';

describe('QueryDeviceComponent', () => {
  let component: QueryDeviceComponent;
  let fixture: ComponentFixture<QueryDeviceComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [QueryDeviceComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(QueryDeviceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
