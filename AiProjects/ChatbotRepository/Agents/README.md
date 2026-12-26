# Agents

An agent gives the chat **tools** (e.g. "set an alarm"). The language model picks the tool from the user's
sentence, in any wording, through MCP. The program runs a local MCP server (`McpServer`) that serves the
tools of every enabled agent, and the chat is its client (`McpAgentRunner`).

Files:

| File | What it is |
|---|---|
| `IChatAgent.cs` | The interface, `ChatAgentBase`, `AgentTool`, `AgentToolResult`, schema helpers |
| `AgentHub.cs` | Finds all agents by itself, gives the message to them, serves tools to the MCP server |
| `McpAgentRunner.cs` | One model conversation: tools in, tool calls out, results back (max 5 steps) |
| `AlarmChatAgent.cs` | The first agent (alarm) – use it as the example |

## Add a new agent (one file)

1. Create `ChatbotRepository\Agents\MyChatAgent.cs` and add it to `AiProjects.csproj` (`<Compile Include=...>`).
2. Derive from `ChatAgentBase`:

```csharp
public sealed class NoteChatAgent : ChatAgentBase
{
    public override string Name { get { return "note"; } }

    // its own on/off switch (missing = on)
    public override bool Enabled { get { return LlmSettings.GetGeneralSetting("NoteAgent", "1") != "0"; } }

    public override IList<AgentTool> Tools
    {
        get
        {
            return new List<AgentTool>
            {
                AgentSchema.Tool("add_note", "Save a short note for the user.",
                    AgentSchema.Props("text", AgentSchema.Prop("string", "The note.")),
                    new[] { "text" })
            };
        }
    }

    // when/how the model should use the tools (added to its instructions)
    public override string Instructions(DateTime now)
    {
        return "NOTES. When the user asks to remember or write down something, call add_note.";
    }

    // cheap check: only messages that pass cost a model call
    public override bool LooksRelated(string text)
    {
        return text.Contains("یادداشت") || text.Contains("note");
    }

    public override AgentToolResult Call(string tool, Dictionary<string, object> arguments)
    {
        // do the work; the returned text is shown to the user
        return AgentToolResult.Ok("📝 یادداشت ذخیره شد.");
    }
}
```

That is all: the class is found by reflection, its tools appear in the MCP server, and the model gets its instructions.

Optional overrides: `Guard` (refuse a dangerous call, e.g. "delete all" the user never said), `IsLookup` (tools that only
read), `Prepare` (runs on the UI thread first), `TryHandleWithRulesAsync` (a way without a model).

## Notes

* Tool names must be unique across agents (the first agent in name order wins).
* `Call` may run on a background thread: do not touch WinForms controls in it.
* A tool that changes something should be careful: the text the user sees is the tool's own answer, so make it say exactly what was done.
* The MCP server listens on the loopback address only. Other MCP clients can use the same tools.
