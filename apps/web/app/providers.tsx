"use client";

// Bọc ApiClientProvider (từ @wallet/api-client) + shared-store ở đây
// Xem packages/api-client/src/ApiClientProvider.tsx

export function Providers({ children }: { children: React.ReactNode }) {
  return <>{children}</>;
}
