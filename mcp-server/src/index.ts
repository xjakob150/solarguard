import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { StdioServerTransport } from '@modelcontextprotocol/sdk/server/stdio.js';
import { registerDataModelResource } from './resources/data-model.js';
import { registerCreateInstallation } from './tools/create-installation.js';
import { registerGetProductionSummary } from './tools/get-production-summary.js';
import { registerListInstallations } from './tools/list-installations.js';
import { registerUpdateInstallationPrice } from './tools/update-installation-price.js';

const server = new McpServer({ name: 'solarguard', version: '1.0.0' });

registerListInstallations(server);
registerGetProductionSummary(server);
registerCreateInstallation(server);
registerUpdateInstallationPrice(server);
registerDataModelResource(server);

const transport = new StdioServerTransport();
await server.connect(transport);
