function required(name: string): string {
  const value = process.env[name];
  if (!value) {
    throw new Error(`Manjka okoljska spremenljivka ${name} (glej mcp-server/.env.example).`);
  }

  return value;
}

export const config = {
  apiUrl: (process.env.SOLARGUARD_API_URL ?? 'http://localhost:8080').replace(/\/$/, ''),
  agentEmail: required('SOLARGUARD_AGENT_EMAIL'),
  agentPassword: required('SOLARGUARD_AGENT_PASSWORD'),
};
