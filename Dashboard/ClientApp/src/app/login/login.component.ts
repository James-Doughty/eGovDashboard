/*
 TESTED 6/14/2024
*/
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LoginPage } from '../Model/Custom/LoginPage';
import { ForgotaccountComponent } from './forgotaccount/forgotaccount.component';
import { LoginComponent } from './login/login.component';
import { PasswordResetInvalidateComponent } from './passwordresetinvalidate/passwordresetinvalidate.component';
import { PasswordresetComponent } from './passwordreset/passwordreset.component';
import { NewAccountComponent } from './newaccount/newaccount.component';
import { SignupComponent } from './signup/signup.component';

@Component({
    selector: 'app-login',
    imports: [FormsModule,
        ForgotaccountComponent,
        LoginComponent,
        NewAccountComponent,
        PasswordresetComponent,
        PasswordResetInvalidateComponent,
        SignupComponent
    ],
    templateUrl: './login.component.html',
    styleUrls: ['./login.component.scss']
})

export class LoginMainComponent {
  public LoginPage = LoginPage;
  public loginPage: LoginPage = LoginPage.Login;

  //Change the page 
  onPageChange = (page: LoginPage) => {
    this.loginPage = page;
  }
}
