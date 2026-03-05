import { ChangeDetectorRef, Component, EventEmitter, HostListener, Input, Output } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { ActivatedRoute } from '@angular/router';

@Component({
    selector: 'card-captured',
    imports: [],
    providers: [],
    templateUrl: './card-captured.component.html',
    styleUrl: './card-captured.component.scss'
})
export class CardCapturedComponent {
  private id: string | undefined = undefined;

  constructor(private route: ActivatedRoute
  ) {
    console.log('params', this.route.snapshot.queryParams);    
  }

  //Get the iframe url
  ngOnInit() {
    if (!this.id) {
      this.route.queryParams.subscribe(params => {
        console.log('params', params);
        this.id = params['ID'];
        console.log('posting id:', this.id);
        window.parent.postMessage({ ePayId: this.id });
      });
    }
  }
}

