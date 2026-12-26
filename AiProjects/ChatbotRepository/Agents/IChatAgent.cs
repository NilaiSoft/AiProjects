using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AiProjects
{
    /// <summary>One tool an agent offers (shown to the model through MCP).</summary>
    public sealed class AgentTool
    {
        public string Name;
        public string Description;

        /// <summary>JSON schema of the arguments: {"type":"object","properties":{...},"required":[...]}.</summary>
        public Dictionary<string, object> InputSchema;
    }

    public sealed class AgentToolResult
    {
        /// <summary>The answer for the model.</summary>
        public string Text = string.Empty;

        /// <summary>The answer for the person, when it should look different (Text when empty).</summary>
        public string UserText = string.Empty;

        public bool IsError;

        public static AgentToolResult Ok(string text)
        {
            return new AgentToolResult { Text = text, UserText = text };
        }

        public static AgentToolResult Fail(string text)
        {
            return new AgentToolResult { Text = text, UserText = text, IsError = true };
        }
    }

    /// <summary>Small helpers to write the JSON schema of a tool in one line each.</summary>
    public static class AgentSchema
    {
        /// <summary>Props("name", Prop("string", "..."), "count", Prop("number", "...")).</summary>
        public static Dictionary<string, object> Props(params object[] nameAndSchema)
        {
            var result = new Dictionary<string, object>();

            for (int i = 0; i + 1 < nameAndSchema.Length; i += 2)
                result[(string)nameAndSchema[i]] = nameAndSchema[i + 1];

            return result;
        }

        /// <summary>type: string | number | boolean.</summary>
        public static Dictionary<string, object> Prop(string type, string description)
        {
            return new Dictionary<string, object> { { "type", type }, { "description", description } };
        }

        public static AgentTool Tool(string name, string description, Dictionary<string, object> properties, string[] required)
        {
            var schema = new Dictionary<string, object> { { "type", "object" }, { "properties", properties } };

            if (required != null) schema["required"] = required;

            return new AgentTool { Name = name, Description = description, InputSchema = schema };
        }
    }

    /// <summary>
    /// An agent of the chat. To add a new agent, write one class that derives from <see cref="ChatAgentBase"/>
    /// (see Agents\README.md): it is found by itself, its tools are served by the MCP server and the model
    /// is told when to use them. Nothing else has to be changed.
    /// </summary>
    public interface IChatAgent
    {
        /// <summary>Short unique name, e.g. "alarm".</summary>
        string Name { get; }

        /// <summary>False = the agent is off (its own setting).</summary>
        bool Enabled { get; }

        IList<AgentTool> Tools { get; }

        /// <summary>When and how to use the tools: added to the model's instructions.</summary>
        string Instructions(DateTime now);

        /// <summary>A cheap check on the message, so ordinary questions never cost a model call.</summary>
        bool LooksRelated(string text);

        /// <summary>Runs one tool. May run on a background thread.</summary>
        AgentToolResult Call(string tool, Dictionary<string, object> arguments);

        /// <summary>A reason to refuse a call (the model sees it), or null to allow it.</summary>
        string Guard(string tool, Dictionary<string, object> arguments, string userText);

        /// <summary>True for tools that only look something up (their text is not the final answer).</summary>
        bool IsLookup(string tool);

        /// <summary>Runs on the UI thread before the model is asked (start a timer, open a store ...).</summary>
        void Prepare();

        /// <summary>
        /// The way without a model or MCP (rules), used when the model has no tool-calling or the server is down.
        /// Returns the reply, or null when the message is not for this agent.
        /// </summary>
        Task<string> TryHandleWithRulesAsync(string text, LlmModelEntry model);
    }

    /// <summary>Defaults for everything optional: an agent only has to write Name, Enabled, Tools, Instructions, LooksRelated and Call.</summary>
    public abstract class ChatAgentBase : IChatAgent
    {
        public abstract string Name { get; }
        public abstract bool Enabled { get; }
        public abstract IList<AgentTool> Tools { get; }
        public abstract string Instructions(DateTime now);
        public abstract bool LooksRelated(string text);
        public abstract AgentToolResult Call(string tool, Dictionary<string, object> arguments);

        public virtual string Guard(string tool, Dictionary<string, object> arguments, string userText) { return null; }

        public virtual bool IsLookup(string tool) { return false; }

        public virtual void Prepare() { }

        public virtual Task<string> TryHandleWithRulesAsync(string text, LlmModelEntry model)
        {
            return Task.FromResult<string>(null);
        }
    }
}
