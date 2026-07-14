import type { ITokenStorage } from "@wallet/api-client";

export const webTokenStorage: ITokenStorage = {
  getToken: async () => localStorage.getItem("access_token"),
  setToken: async (t) => localStorage.setItem("access_token", t),
  clearToken: async () => localStorage.removeItem("access_token"),
};
