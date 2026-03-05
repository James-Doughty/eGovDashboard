import { PasswordConfig } from "./PasswordConfig";
import { UserNameConfig } from "./UserNameConfig";

export class UserNamePasswordConfiguration {
  UserName: UserNameConfig;
  PasswordConfig: PasswordConfig;

  constructor(config: {
    UserName: UserNameConfig;
    PasswordConfig: PasswordConfig;
    }) {
    this.UserName = {
      value: config.UserName.value,
      visible: config.UserName.visible !== undefined ? config.UserName.visible : true,
      readonly: config.UserName.readonly !== undefined ? config.UserName.readonly : true,
    };
    this.PasswordConfig = {
      value: config.PasswordConfig.value,
      visible: config.PasswordConfig.visible !== undefined ? config.PasswordConfig.visible : true,
      readonly: config.PasswordConfig.readonly !== undefined ? config.PasswordConfig.readonly : true,
      checkPasswordUsage: config.PasswordConfig.checkPasswordUsage !== undefined ? config.PasswordConfig.checkPasswordUsage : true,
    };
  }
}
