import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { apiRequest } from '../api-client.js';
import { Installation } from '../types.js';

export function registerListInstallations(server: McpServer) {
  server.registerTool(
    'list_installations',
    {
      title: 'Seznam sistemov',
      description:
        'Prebere seznam vseh sončnih elektrarn (sistemov) v SolarGuardu - ime, naslov, lokacija, nazivna moč, cena elektrike. Uporabi, ko potrebuješ ID sistema za druga orodja, ali ko uporabnik vpraša, kateri sistemi obstajajo.',
      inputSchema: {},
    },
    async () => {
      const installations = await apiRequest<Installation[]>('GET', '/api/installations');

      return {
        content: [{ type: 'text', text: JSON.stringify(installations, null, 2) }],
      };
    },
  );
}
