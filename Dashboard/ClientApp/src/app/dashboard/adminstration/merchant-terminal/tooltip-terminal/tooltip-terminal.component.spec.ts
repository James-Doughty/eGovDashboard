import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TooltipTerminalComponent } from './tooltip-terminal.component';

describe('TooltipTerminalComponent', () => {
  let component: TooltipTerminalComponent;
  let fixture: ComponentFixture<TooltipTerminalComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TooltipTerminalComponent]
    });
    fixture = TestBed.createComponent(TooltipTerminalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
