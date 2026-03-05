import { Injectable, NgModule } from "@angular/core";
import { Router } from "@angular/router";
import { UserPayloadService } from "./UserPayload.service";

@Injectable({
  providedIn: 'root'
})
@NgModule({
  providers: [UserPayloadService]
})
export class SecurityService {

  constructor(private userPayloadService: UserPayloadService, private router: Router) {

  }

  public apply() {
    this.userPayloadService.get_User(true).subscribe((u) => {
      u.userAccessControl?.forEach((n) => {
        if (!n.access && n.control) {
          this.removeElementById(n.control);
        }
      });
    });
  }

  private removeElementById(id: string) {
    const element = document.getElementById(id);
    if (element) {
      element.remove();
    };
  }

}
