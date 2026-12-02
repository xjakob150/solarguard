import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { z } from 'zod';
import { ApiError, apiRequest } from '../api-client.js';
import { Installation } from '../types.js';

export function registerCreateInstallation(server: McpServer) {
  server.registerTool(
    'create_installation',
    {
      title: 'Registracija novega sistema',
      description:
        'Ustvari nov sistem (sončno elektrarno) v SolarGuardu. Zapiše (write) nov zapis v bazo - uporabi samo, ko uporabnik to izrecno želi.',
      inputSchema: {
        name: z.string().min(2).max(200).describe('Naziv sistema, npr. "Hiša Novak"'),
        address: z.string().min(2).max(300).describe('Naslov sistema'),
        latitude: z.number().min(-90).max(90).describe('Geografska širina'),
        longitude: z.number().min(-180).max(180).describe('Geografska dolžina'),
        installationDate: z.string().date().describe('Datum namestitve v formatu YYYY-MM-DD'),
        ratedPowerKw: z.number().positive().max(1000).describe('Nazivna moč v kW'),
        electricityPrice: z.number().positive().max(10).optional().describe('Cena elektrike v €/kWh (neobvezno)'),
      },
    },
    async (input) => {
      try {
        const created = await apiRequest<Installation>('POST', '/api/installations', {
          name: input.name,
          address: input.address,
          latitude: input.latitude,
          longitude: input.longitude,
          installationDate: input.installationDate,
          ratedPowerKw: input.ratedPowerKw,
          electricityPrice: input.electricityPrice ?? null,
        });

        return {
          content: [{ type: 'text', text: `Sistem ustvarjen.\n${JSON.stringify(created, null, 2)}` }],
        };
      } catch (e) {
        if (e instanceof ApiError) {
          return { content: [{ type: 'text', text: `Ustvarjanje sistema ni uspelo (HTTP ${e.status}): ${e.message}` }], isError: true };
        }

        throw e;
      }
    },
  );
}
