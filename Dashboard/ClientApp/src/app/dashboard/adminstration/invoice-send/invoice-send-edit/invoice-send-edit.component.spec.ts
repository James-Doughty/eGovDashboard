import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InvoiceSendEditComponent } from './invoice-send-edit.component';

describe('InvoiceSendEditComponent', () => {
  let component: InvoiceSendEditComponent;
  let fixture: ComponentFixture<InvoiceSendEditComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvoiceSendEditComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(InvoiceSendEditComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
