export interface ITokenStorage {
  getToken(): Promise<string | null>;
  setToken(token: string): Promise<void>;
  clearToken(): Promise<void>;
}

export interface ApiClientConfig {
  baseUrl: string;
  tokenStorage: ITokenStorage;
}
