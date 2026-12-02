import { readFile } from 'node:fs/promises';
import { McpServer } from '@modelcontextprotocol/sdk/server/mcp.js';
import { StdioServerTransport } from '@modelcontextprotocol/sdk/server/stdio.js';

const schema = JSON.parse(await readFile(new URL('./claim-schema.json', import.meta.url), 'utf8'));
const server = new McpServer({ name: 'p09-claims', version: '1.0.0' });
server.registerTool('describe_claim_schema', {
  description: 'Returns a fixed fictional claims schema snapshot. No live database, secrets or writes.',
  inputSchema: {},
  annotations: { readOnlyHint: true, destructiveHint: false, idempotentHint: true, openWorldHint: false }
}, async () => {
  console.error('[p09-claims] describe_claim_schema called');
  return { content: [{ type: 'text', text: JSON.stringify(schema, null, 2) }] };
});
await server.connect(new StdioServerTransport());
