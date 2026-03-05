import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InvoiceManualEntriesComponent } from './invoice-manual-entries.component';

describe('InvoiceManualEntriesComponent', () => {
  let component: InvoiceManualEntriesComponent;
  let fixture: ComponentFixture<InvoiceManualEntriesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvoiceManualEntriesComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(InvoiceManualEntriesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
