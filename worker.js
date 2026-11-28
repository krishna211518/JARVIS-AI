const corsHeaders = {
  "Access-Control-Allow-Origin": "*",
  "Access-Control-Allow-Methods": "POST, OPTIONS",
  "Access-Control-Allow-Headers": "Content-Type"
};

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    if (request.method === "OPTIONS") return new Response(null, { headers: corsHeaders });
    if (url.pathname === "/api/health" && request.method === "GET") {
      return Response.json({ ok: true, service: "JARVIS AI gateway", configured: Boolean(env.AI_API_KEY) }, { headers: corsHeaders });
    }
    if (url.pathname !== "/api/chat" || request.method !== "POST") {
      return Response.json({ error: "Not found" }, { status: 404, headers: corsHeaders });
    }
    if (!env.AI_API_KEY) {
      return Response.json({ error: "AI backend is not configured. Add the provider key as a server-side secret." }, { status: 503, headers: corsHeaders });
    }
    try {
      const body = await request.json();
      const messages = Array.isArray(body.messages) ? body.messages.slice(-12) : [];
      if (!messages.length || messages.some(m => !["user", "assistant"].includes(m.role) || typeof m.content !== "string")) {
        return Response.json({ error: "Send a valid messages array." }, { status: 400, headers: corsHeaders });
      }
      const upstream = await fetch("https://api.openai.com/v1/chat/completions", {
        method: "POST",
        headers: { "Authorization": `Bearer ${env.AI_API_KEY}`, "Content-Type": "application/json" },
        body: JSON.stringify({
          model: env.AI_MODEL || "gpt-4.1-mini",
          messages: [
            { role: "system", content: "You are JARVIS, a helpful, calm, concise personal assistant. Be honest about limitations. Never claim to control a device or perform an action unless an authorized integration actually did it. Ask for confirmation before any consequential action." },
            ...messages
          ],
          temperature: 0.7,
          max_tokens: 700
        })
      });
      const data = await upstream.json();
      if (!upstream.ok) return Response.json({ error: data.error?.message || "AI provider request failed." }, { status: 502, headers: corsHeaders });
      const answer = data.choices?.[0]?.message?.content;
      if (!answer) return Response.json({ error: "The AI provider returned an empty response." }, { status: 502, headers: corsHeaders });
      return Response.json({ reply: answer }, { headers: corsHeaders });
    } catch (error) {
      return Response.json({ error: "Request could not be processed." }, { status: 400, headers: corsHeaders });
    }
  }
};
