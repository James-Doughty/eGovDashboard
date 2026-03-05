import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StatusfilterComponent } from './statusfilter.component';

describe('StatusfilterComponent', () => {
  let component: StatusfilterComponent;
  let fixture: ComponentFixture<StatusfilterComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [StatusfilterComponent]
    });
    fixture = TestBed.createComponent(StatusfilterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
