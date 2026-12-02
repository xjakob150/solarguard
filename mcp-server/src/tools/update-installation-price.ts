import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { z } from 'zod';
import { ApiError, apiRequest } from '../api-client.js';
import { Installation } from '../types.js';

export function registerUpdateInstallationPrice(server: McpServer) {
  server.registerTool(
    'update_installation_price',
    {
      title: 'Posodobitev cene elektrike',
      description:
        'Posodobi ceno elektrike (€/kWh) za obstoječ sistem - vpliva na izračun finančnega prihranka za naprej (pretekli prihranek se ne preračuna). Zapiše (write) spremembo v bazo.',
      inputSchema: {
        installationId: z.string().uuid().describe('ID sistema iz list_installations'),
        electricityPrice: z.number().positive().max(10).describe('Nova cena elektrike v €/kWh (0-10)'),
      },
    },
    async ({ installationId, electricityPrice }) => {
      try {
        const existing = await apiRequest<Installation>('GET', `/api/installations/${installationId}`);
        const updated: Installation = { ...existing, electricityPrice };
        await apiRequest<void>('PUT', `/api/installations/${installationId}`, updated);

        return {
          content: [{ type: 'text', text: `Cena elektrike za "${existing.name}" posodobljena na ${electricityPrice} €/kWh.` }],
        };
      } catch (e) {
        if (e instanceof ApiError && e.status === 404) {
          return { content: [{ type: 'text', text: `Sistem z ID ${installationId} ne obstaja ali ni dostopen.` }], isError: true };
        }

        if (e instanceof ApiError) {
          return { content: [{ type: 'text', text: `Posodobitev ni uspela (HTTP ${e.status}): ${e.message}` }], isError: true };
        }

        throw e;
      }
    },
  );
}
