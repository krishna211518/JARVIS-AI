# J.A.R.V.I.S. — Personal AI Assistant

A mobile-friendly, Stark-inspired assistant interface for Android and Windows.

## Current status
- Responsive futuristic dashboard, chat, clock and quick commands
- Browser speech recognition where supported
- Secure backend code in `worker.js`
- Cloudflare Workers AI binding configured in `wrangler.toml`
- Frontend prepared to call `/api/chat`

The AI backend source is ready, but it is **not live until the Worker is deployed and its URL is added to `API_BASE` in `index.html`**. Until then, the page uses demo replies.

## Deploy the AI backend
1. Open your Cloudflare dashboard and go to **Workers & Pages**.
2. Create a Worker named `jarvis-ai-gateway`.
3. Open the Worker editor and replace its starter code with the contents of `worker.js`, then deploy.
4. In the Worker settings, add a **Workers AI binding** named `AI` (binding type: AI), then deploy again. The binding lets the Worker call the model without putting a provider API key in the website.
5. Open the Worker URL and check `/api/health`. It should return JSON with `"ok": true` and `"aiBinding": true`.
6. Copy the Worker base URL (without `/api/chat`) into `const API_BASE = "";` near the top of the chat script in `index.html`. Commit the change and reload the website.

Cloudflare's official guide: https://developers.cloudflare.com/workers-ai/configuration/bindings/

**Account note:** Workers AI availability and usage limits depend on the Cloudflare account. Ask a parent/guardian to review account setup and any billing or usage terms before enabling paid features.

## Run the interface
Open `index.html` in a modern browser. For microphone support, use HTTPS and allow microphone permission.

## Roadmap
1. AI chat gateway (backend source prepared; deployment required)
2. Natural voice replies
3. User-controlled memory with clear settings
4. Android companion and Windows desktop bridge
5. Permission-gated device actions with confirmation before sensitive operations

## Safety and privacy
Never put API keys, passwords, tokens, or private personal data in frontend code or a public repository. Device actions should be explicit, limited, and confirmed by the user.

## Project
JARVIS-AI · Built step by step.
