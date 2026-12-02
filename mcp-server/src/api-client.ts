import { config } from './config.js';

interface LoginResponse {
  token: string;
  expiresAt: string;
}

let cachedToken: { value: string; expiresAt: number } | null = null;

async function login(): Promise<string> {
  const res = await fetch(`${config.apiUrl}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ email: config.agentEmail, password: config.agentPassword }),
  });
  if (!res.ok) {
    throw new Error(`Prijava MCP agenta v SolarGuard API ni uspela (HTTP ${res.status}). Preveri SOLARGUARD_AGENT_EMAIL/PASSWORD.`);
  }

  const data = (await res.json()) as LoginResponse;
  cachedToken = { value: data.token, expiresAt: Date.parse(data.expiresAt) };

  return data.token;
}

async function getToken(): Promise<string> {
  const safetyMarginMs = 60_000;
  if (cachedToken && cachedToken.expiresAt - safetyMarginMs > Date.now()) {
    return cachedToken.value;
  }

  return login();
}

export class ApiError extends Error {
  constructor(public status: number, message: string) {
    super(message);
  }
}

export async function apiRequest<T>(method: string, path: string, body?: unknown): Promise<T> {
  const call = async (token: string) =>
    fetch(`${config.apiUrl}${path}`, {
      method,
      headers: {
        Authorization: `Bearer ${token}`,
        ...(body === undefined ? {} : { 'Content-Type': 'application/json' }),
      },
      body: body === undefined ? undefined : JSON.stringify(body),
    });

  let res = await call(await getToken());
  if (res.status === 401) {
    // žeton je lahko potekel prej, kot kaže ExpiresAt - prijavi se znova enkrat
    res = await call(await login());
  }

  if (!res.ok) {
    const text = await res.text().catch(() => '');
    throw new ApiError(res.status, text || `HTTP ${res.status}`);
  }

  if (res.status === 204) {
    return undefined as T;
  }

  return (await res.json()) as T;
}
