using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiProjects
{
    internal sealed class ChatWheelMessageFilter : IMessageFilter
    {
        private const int WM_MOUSEWHEEL = 0x020A;

        private readonly FlowLayoutPanel _panel;

        public ChatWheelMessageFilter(FlowLayoutPanel panel)
        {
            _panel = panel;
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WM_MOUSEWHEEL)
                return false;

            if (_panel == null ||
                _panel.IsDisposed ||
                !_panel.IsHandleCreated ||
                !_panel.Visible ||
                !_panel.AutoScroll)
            {
                return false;
            }

            Point mousePosition = Control.MousePosition;

            Rectangle panelBounds =
                _panel.RectangleToScreen(_panel.ClientRectangle);

            // فقط وقتی موس داخل محدوده چت است
            if (!panelBounds.Contains(mousePosition))
                return false;

            int delta = (short)(
                ((long)m.WParam >> 16) & 0xFFFF);

            int direction = Math.Sign(delta);

            if (direction == 0)
                return true;

            int maxScroll = Math.Max(
                0,
                _panel.DisplayRectangle.Height -
                _panel.ClientSize.Height);

            int currentScroll = -_panel.AutoScrollPosition.Y;

            int scrollStep = 60;

            int newScroll = currentScroll -
                (delta / 120) * scrollStep;

            newScroll = Math.Max(
                0,
                Math.Min(maxScroll, newScroll));

            _panel.AutoScrollPosition =
                new Point(0, newScroll);

            return true;
        }
    }
}
