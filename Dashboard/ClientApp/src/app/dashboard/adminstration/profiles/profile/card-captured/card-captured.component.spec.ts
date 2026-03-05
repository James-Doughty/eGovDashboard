import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CardCaptureComponent } from '../card-capture/card-capture.component';


describe('CardCaptureComponent', () => {
  let component: CardCaptureComponent;
  let fixture: ComponentFixture<CardCaptureComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CardCaptureComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CardCaptureComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
