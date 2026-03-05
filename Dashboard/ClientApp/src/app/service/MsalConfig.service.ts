import {
  Injectable
} from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Configuration } from "@azure/msal-browser";

@Injectable({
  providedIn: 'root',
})
export class MsalConfigService {
  private msalConfigUrl = '/api/msal-config'; // URL to fetch the MSAL configuration

  constructor(private http: HttpClient) { }

  // Get the MSAL configuration from the specified URL
  public getMsalConfig(): Observable<Configuration> {
    // Create a new observable to handle the asynchronous HTTP request
    return new Observable<Configuration>((observer) => {
      // Use HttpClient to fetch the MSAL configuration from the specified URL
      this.http.get<Configuration>(this.msalConfigUrl).subscribe((response: any) => {
        // Create a new configuration object using the retrieved auth data
        let configuration: Configuration = {
          auth: response.auth,
        };

        // Emit the configuration object to the observer
        observer.next(configuration);
        observer.complete();
      });
    });
  }
}
