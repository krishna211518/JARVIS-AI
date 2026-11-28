const ALLOWED_ORIGINS = new Set([
  "https://krishna211518.github.io",
  "http://localhost:8000",
  "http://127.0.0.1:8000"
]);

function cors(request) {
  const origin = request.headers.get("Origin") || "";
  const allowed = ALLOWED_ORIGINS.has(origin) ? origin : "https://krishna211518.github.io";
  return {
    "Access-Control-Allow-Origin": allowed,
    "Access-Control-Allow-Methods": "POST, OPTIONS, GET",
    "Access-Control-Allow-Headers": "Content-Type",
    "Vary": "Origin"
  };
}

export default {
  async fetch(request, env) {
    const headers = cors(request);
    const url = new URL(request.url);
    if (request.method === "OPTIONS") return new Response(null, { headers });
    if (url.pathname === "/api/health" && request.method === "GET") {
      return Response.json({ ok: true, service: "JARVIS AI gateway", aiBinding: Boolean(env.AI) }, { headers });
    }
    if (url.pathname !== "/api/chat" || request.method !== "POST") {
      return Response.json({ error: "Not found" }, { status: 404, headers });
    }
    if (!env.AI) {
      return Response.json({ error: "Workers AI binding is not configured." }, { status: 503, headers });
    }
    try {
      const body = await request.json();
      const messages = Array.isArray(body.messages) ? body.messages.slice(-12) : [];
      if (!messages.length || messages.some(m => !["user", "assistant"].includes(m.role) || typeof m.content !== "string" || m.content.length > 4000)) {
        return Response.json({ error: "Send up to 12 valid chat messages (each under 4,000 characters)." }, { status: 400, headers });
      }
      const result = await env.AI.run("@cf/google/gemma-4-26b-a4b-it", {
        messages: [
          { role: "system", content: "You are JARVIS, a helpful, calm, concise personal assistant. Respond in the language the user uses. Be honest about limitations. Never claim to control a device or perform an action unless an authorized integration actually did it. Ask for confirmation before any consequential action." },
          ...messages
        ],
        max_tokens: 700
      });
      const answer = result?.response || result?.choices?.[0]?.message?.content || result?.output_text;
      if (!answer) return Response.json({ error: "The AI model returned an empty response." }, { status: 502, headers });
      return Response.json({ reply: answer }, { headers });
    } catch (error) {
      return Response.json({ error: "AI request failed. Check Workers AI availability and account limits." }, { status: 502, headers });
    }
  }
};
