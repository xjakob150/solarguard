import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { z } from 'zod';
import { ApiError, apiRequest } from '../api-client.js';
import { ProductionComparison, Savings } from '../types.js';

const PERIODS = ['dan', 'teden', 'mesec', 'leto'] as const;

export function registerGetProductionSummary(server: McpServer) {
  server.registerTool(
    'get_production_summary',
    {
      title: 'Povzetek proizvodnje in prihranka',
      description:
        'Prebere dejansko proti pričakovani proizvodnji in izračunan finančni prihranek za izbran sistem in obdobje. Potrebuje installationId iz orodja list_installations.',
      inputSchema: {
        installationId: z.string().uuid().describe('ID sistema (installation), npr. iz list_installations'),
        period: z.enum(PERIODS).default('mesec').describe('Obdobje: dan, teden, mesec ali leto'),
      },
    },
    async ({ installationId, period }) => {
      try {
        const [production, savings] = await Promise.all([
          apiRequest<ProductionComparison>('GET', `/api/installations/${installationId}/production?period=${period}`),
          apiRequest<Savings>('GET', `/api/installations/${installationId}/savings`),
        ]);

        return {
          content: [{ type: 'text', text: JSON.stringify({ production, savings }, null, 2) }],
        };
      } catch (e) {
        if (e instanceof ApiError && e.status === 404) {
          return { content: [{ type: 'text', text: `Sistem z ID ${installationId} ne obstaja ali ni dostopen.` }], isError: true };
        }

        throw e;
      }
    },
  );
}
