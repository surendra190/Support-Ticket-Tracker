import axios from "axios";

let csrfToken: string | null = null;

export const setCsrfToken = (token: string | null): void => {
  csrfToken = token;
};

const api = axios.create({
  // Keep this URL aligned with your running .NET API.
  baseURL: import.meta.env.VITE_API_BASE_URL,

  // Required for the browser to send and receive the HttpOnly auth cookie.
  withCredentials: true,

  headers: {
    "Content-Type": "application/json",
  },
});

// Attach the CSRF request token to requests that can change server state.
api.interceptors.request.use((config) => {
  const method = (config.method || "get").toLowerCase();

  const requiresCsrf = ["post", "put", "patch", "delete"].includes(method);

  if (requiresCsrf && csrfToken) {
    config.headers["X-CSRF-TOKEN"] = csrfToken;
  }

  return config;
});

export default api;
