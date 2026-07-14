import * as SecureStore from "expo-secure-store";
import type { ITokenStorage } from "@wallet/api-client";

export const mobileTokenStorage: ITokenStorage = {
  getToken: () => SecureStore.getItemAsync("access_token"),
  setToken: (t) => SecureStore.setItemAsync("access_token", t),
  clearToken: () => SecureStore.deleteItemAsync("access_token"),
};
