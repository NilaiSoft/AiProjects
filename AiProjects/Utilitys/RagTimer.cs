using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>
    /// Measures the stages of one question (rewrite, embedding, search, prompt, first token, answer)
    /// and appends one line per question to Data\RagTiming.log (and the Debug output).
    /// Only measures: it never changes what the program does.
    /// </summary>
    public sealed class RagTimer
    {
        private readonly Stopwatch _total = Stopwatch.StartNew();
        private readonly StringBuilder _stages = new StringBuilder();
        private long _last;

        public void Mark(string stage)
        {
            long now = _total.ElapsedMilliseconds;

            _stages.Append(stage).Append('=').Append(now - _last).Append("ms ");
            _last = now;
        }

        public void Write(string details)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                          " | total=" + _total.ElapsedMilliseconds + "ms | " +
                          _stages + "| " + (details ?? string.Empty);

            Debug.WriteLine("[TIMING] " + line);

            try
            {
                string folder = Path.Combine(Application.StartupPath, "Data");

                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                File.AppendAllText(Path.Combine(folder, "RagTiming.log"), line + Environment.NewLine, Encoding.UTF8);
            }
            catch
            {
                // A log problem must never affect the answer.
            }
        }
    }
}
