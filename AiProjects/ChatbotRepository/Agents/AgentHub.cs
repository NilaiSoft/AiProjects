using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace AiProjects
{
    /// <summary>
    /// The one door of all agents. Every class that implements <see cref="IChatAgent"/> is found by itself.
    /// The chat calls <see cref="TryHandleAsync"/>; the MCP server calls <see cref="Tools"/> and <see cref="CallTool"/>.
    /// </summary>
    public static class AgentHub
    {
        private static readonly object Sync = new object();
        private static List<IChatAgent> _all;

        public static IList<IChatAgent> All
        {
            get
            {
                lock (Sync)
                {
                    if (_all == null) _all = Discover();

                    return _all;
                }
            }
        }

        public static List<IChatAgent> Enabled()
        {
            var list = new List<IChatAgent>();

            foreach (IChatAgent agent in All)
            {
                try
                {
                    if (agent.Enabled) list.Add(agent);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Agent " + agent.Name + " Enabled failed: " + ex.Message);
                }
            }

            return list;
        }

        private static List<IChatAgent> Discover()
        {
            Type[] types;

            try
            {
                types = typeof(AgentHub).Assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                types = ex.Types.Where(t => t != null).ToArray();
            }

            var list = new List<IChatAgent>();

            foreach (Type type in types)
            {
                if (type.IsAbstract || type.IsInterface || !typeof(IChatAgent).IsAssignableFrom(type)) continue;
                if (type.GetConstructor(Type.EmptyTypes) == null) continue;

                try
                {
                    list.Add((IChatAgent)Activator.CreateInstance(type));
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Agent " + type.Name + " could not be created: " + ex.Message);
                }
            }

            return list.OrderBy(a => a.Name, StringComparer.Ordinal).ToList();
        }

        /// <summary>The tools of all enabled agents. A name used twice is offered once (the first agent wins).</summary>
        public static IList<AgentTool> Tools()
        {
            var tools = new List<AgentTool>();
            var names = new HashSet<string>();

            foreach (IChatAgent agent in Enabled())
            {
                foreach (AgentTool tool in agent.Tools)
                {
                    if (names.Add(tool.Name)) tools.Add(tool);
                }
            }

            return tools;
        }

        public static IChatAgent FindByTool(string toolName)
        {
            return Enabled().FirstOrDefault(a => a.Tools.Any(t => t.Name == toolName));
        }

        public static AgentToolResult CallTool(string toolName, Dictionary<string, object> arguments)
        {
            IChatAgent agent = FindByTool(toolName);

            if (agent == null) return AgentToolResult.Fail("Unknown tool: " + toolName);

            try
            {
                return agent.Call(toolName, arguments ?? new Dictionary<string, object>());
            }
            catch (Exception ex)
            {
                return AgentToolResult.Fail("Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Gives the message to the agents. Handled = false means it is not for any agent and the normal
        /// document answer (RAG) must follow. Order: the model with MCP tools; if that does not work, the
        /// rules of each agent.
        /// </summary>
        public static async Task<AlarmAgentResult> TryHandleAsync(string text, LlmModelEntry model)
        {
            List<IChatAgent> active = Enabled();

            if (active.Count == 0 || string.IsNullOrWhiteSpace(text))
                return new AlarmAgentResult();

            // Any wording: the model chooses a tool of the MCP server.
            if (model != null && LlmSettings.GetGeneralSetting("AlarmMcp", "1") != "0" &&
                active.Any(a => SafeLooksRelated(a, text)))
            {
                try
                {
                    foreach (IChatAgent agent in active) agent.Prepare();

                    McpOutcome outcome = await McpAgentRunner.RunAsync(text, model, active);

                    if (outcome.Kind == McpOutcomeKind.Handled)
                        return new AlarmAgentResult { Handled = true, Reply = outcome.Reply };

                    if (!string.IsNullOrEmpty(outcome.Error))
                        System.Diagnostics.Debug.WriteLine("MCP agent failed: " + outcome.Error);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("MCP agent failed: " + ex.Message);
                }
            }

            // The way without a model: each agent's own rules.
            foreach (IChatAgent agent in active)
            {
                try
                {
                    agent.Prepare();

                    string reply = await agent.TryHandleWithRulesAsync(text, model);

                    if (reply != null) return new AlarmAgentResult { Handled = true, Reply = reply };
                }
                catch (Exception ex)
                {
                    return new AlarmAgentResult { Handled = true, Reply = "❌ مشکل در ایجنت «" + agent.Name + "»:\r\n" + ex.Message };
                }
            }

            return new AlarmAgentResult();
        }

        private static bool SafeLooksRelated(IChatAgent agent, string text)
        {
            try
            {
                return agent.LooksRelated(text);
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
