export type AuthUser = {
  id: string;
  email: string;
  fullName: string;
  role: "Admin";
};

export type AuthSession = {
  accessToken: string;
  tokenType: string;
  expiresAtUtc: string;
  user: AuthUser;
};
