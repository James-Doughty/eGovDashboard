import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InvoiceManualEntryComponent } from './invoice-manual-entry.component';

describe('InvoiceManualEntryComponent', () => {
  let component: InvoiceManualEntryComponent;
  let fixture: ComponentFixture<InvoiceManualEntryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvoiceManualEntryComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(InvoiceManualEntryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
