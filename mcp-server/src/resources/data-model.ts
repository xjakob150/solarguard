import { readFile } from 'node:fs/promises';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';

const here = dirname(fileURLToPath(import.meta.url));
// src/resources (dev) ali dist/resources (build) -> .. -> mcp-server -> ../.. -> koren repozitorija
const dataModelPath = join(here, '..', '..', '..', 'docs', '03-podatkovni-model.md');

export function registerDataModelResource(server: McpServer) {
  server.registerResource(
    'data-model',
    'solarguard://docs/data-model',
    {
      title: 'Podatkovni model SolarGuard',
      description:
        'Entitete (Uporabnik, Sistem, Naprava, Meritev, Alarm, ServisniNalog) in povezave med njimi - koristen kontekst preden kličeš orodja ali sklepaš o podatkih iz njih.',
      mimeType: 'text/markdown',
    },
    async (uri) => {
      const text = await readFile(dataModelPath, 'utf-8');

      return { contents: [{ uri: uri.href, mimeType: 'text/markdown', text }] };
    },
  );
}
