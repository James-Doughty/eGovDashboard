import { ComponentFixture, TestBed } from '@angular/core/testing';
import { InvoiceGroupComponent } from './invoice-group/invoice-group.component';


describe('InvoiceGroupComponent', () => {
  let component: InvoiceGroupComponent;
  let fixture: ComponentFixture<InvoiceGroupComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InvoiceGroupComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(InvoiceGroupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
