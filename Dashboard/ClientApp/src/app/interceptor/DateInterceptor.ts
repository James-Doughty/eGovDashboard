import { Injectable } from '@angular/core';
import { HttpEvent, HttpInterceptor, HttpHandler, HttpRequest, HttpResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable()
export class DateInterceptor implements HttpInterceptor {
  constructor() { }

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    // Clone the request to avoid mutating the original request
    let clonedReq = req.clone();

    // Handle outgoing requests
    if ((clonedReq.method === 'POST' || clonedReq.method === 'PUT') && req.body) {
      const bodyWithSerializedDates = this.serializeDates(req.body);
      clonedReq = req.clone({ body: bodyWithSerializedDates });
    }

    // Handle incoming responses
    return next.handle(req).pipe(
      map((event: HttpEvent<any>) => {
        if (event instanceof HttpResponse) {
          if (event.body) {
            const bodyWithDeserializedDates = this.deserializeDates(event.body);
            return event.clone({ body: bodyWithDeserializedDates });
          }
        }
        return event;
      })
    );
  }


  private serializeDates(body: any): any {
    // Recursively traverse the body object to find and serialize Date objects
    if (body && typeof body === 'object') {
      for (const key in body) {
        if (body.hasOwnProperty(key)) {
          if (body[key] instanceof Date) {
            console.log('serializeDates', body[key], body[key].toISOString());
            body[key] = body[key].toISOString(); // Convert Date to ISO string
          } else if (typeof body[key] === 'object') {
            body[key] = this.serializeDates(body[key]); // Recursive call for nested objects
          }
        }
      }
    }
    return body;
  }

  private deserializeDates(body: any): any {
    // Recursively traverse the body object to find and deserialize ISO strings to Date objects
    if (body && typeof body === 'object') {
      for (const key in body) {
        if (body.hasOwnProperty(key)) {
          if (typeof body[key] === 'string' && this.isISOString(body[key])) {
            body[key] = new Date(body[key]); // Parse ISO string to Date
          } else if (typeof body[key] === 'object') {
            body[key] = this.deserializeDates(body[key]); // Recursive call for nested objects
          }
        }
      }
    }
    return body;
  }

  private isISOString(value: string): boolean {
    // Check if the value is an ISO string
    return /\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d{3})?Z?/.test(value);
  }
}
