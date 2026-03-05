import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Iotp_Country_Model } from '../Model/Base/Iotp_Country_Model';
import { Iotp_CountryService } from '../service/Iotp_CountryService.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import * as _ from 'lodash';

@Component({
    selector: 'country',
    imports: [FormsModule, CommonModule, Iotp_CountryService],
    templateUrl: './country.component.html',
    styleUrl: './country.component.scss'
})
export class CountryComponent {
  // Private variable to store the selected country ID
  private _country_id: number | null | undefined;
  private _isLoading: boolean = false;
  private _required: boolean = false;

  get isLoading() {
    return this._isLoading;
  }
  set isLoading(value: boolean) {
    this._isLoading = value;
  }

  @Input() get required() {
    return this._required;
  }
  set required(value: boolean) {
    this._required = value;
  }

  // Input property with getter and setter for two-way binding
  @Input() get country_id() {
    return this._country_id;
  }
  set country_id(value: number | null | undefined) {
    this._country_id = value;
    this.country_idChange.emit(this.country_id); // Emit the updated value to notify the parent
  }

  // Output event emitter for two-way binding to notify parent about country ID changes
  @Output() country_idChange = new EventEmitter<number | null | undefined>();

  // Output event emitter to notify parent when country data is loaded
  @Output() loadedEvent = new EventEmitter<boolean>();

  // Observable to store the list of countries
  public countries: Iotp_Country_Model[] | null = null;

  // Inject the country service to fetch country data
  constructor(private countryService: Iotp_CountryService) { }

  // Lifecycle hook - Called when the component is initialized
  ngOnInit(): void {
    this.getCountries(); // Fetch the country list on initialization
  }

  // Fetch the list of countries from the service
  getCountries(): void {
    
    this._isLoading = true;
    // Subscribe to the observable to retrieve data and notify the parent component
    this.countryService.getList().subscribe(
      {
        next: (countries) => {
          this.countries = countries;
          this._isLoading = false;
          //Default the country to usa
          var country = _.find(countries, (c) => c.alpha3Code === 'USA');
          if (country) {
            this._country_id = country.id;
          }
          this.loadedEvent.emit(true); // Emit the loaded country data
        },
        error: (error) => {
          console.error('Error fetching countries:', error);
          this.isLoading = false;
          this.loadedEvent.emit(true);
        }
      }
    );
  }
}
