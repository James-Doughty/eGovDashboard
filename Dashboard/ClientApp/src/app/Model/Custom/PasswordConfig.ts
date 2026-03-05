export interface PasswordConfig {
  value: string | null | undefined;
  readonly: boolean;
  visible: boolean;
  checkPasswordUsage: boolean;
}
