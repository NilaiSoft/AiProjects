using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>
    /// The window (and sound) of an alarm that came due. It stays on top until it is stopped or
    /// snoozed; the sound stops by itself after a few minutes. The controls live in
    /// frmAlarmRing.Designer.cs.
    /// </summary>
    public partial class frmAlarmRing : Form
    {
        private readonly AlarmEntry _alarm;
        private SoundPlayer _player;
        private Timer _beepTimer;
        private Timer _stopSoundTimer;

        public frmAlarmRing(AlarmEntry alarm)
        {
            InitializeComponent();

            _alarm = alarm;

            lblMessage.Text = string.IsNullOrWhiteSpace(alarm.Message) ? "آلارم" : alarm.Message;
            lblTime.Text = AlarmAgent.DescribeTime(alarm.DueAt);

            double lateMinutes = (DateTime.Now - alarm.DueAt).TotalMinutes;

            // Came due while the program was closed / the computer was off.
            lblLate.Text = lateMinutes >= 2
                ? ("این آلارم " + Math.Round(lateMinutes).ToString("0") + " دقیقه پیش بود (برنامه بسته بود).").ToPersianNumbers()
                : string.Empty;

            Text = "آلارم — " + lblMessage.Text;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Activate();
            StartSound();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopSound();

            base.OnFormClosed(e);
        }

        // ------------------------------------------------------------------
        // Sound
        // ------------------------------------------------------------------

        private void StartSound()
        {
            try
            {
                string wav = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Media", "Alarm01.wav");

                if (File.Exists(wav))
                {
                    _player = new SoundPlayer(wav);
                    _player.PlayLooping();
                }
                else
                {
                    // No sound file: repeat the system "exclamation" sound.
                    _beepTimer = new Timer { Interval = 1500 };
                    _beepTimer.Tick += (s, e) => SystemSounds.Exclamation.Play();
                    _beepTimer.Start();
                    SystemSounds.Exclamation.Play();
                }

                // Do not ring forever.
                _stopSoundTimer = new Timer { Interval = 3 * 60 * 1000 };
                _stopSoundTimer.Tick += (s, e) => StopSound();
                _stopSoundTimer.Start();
            }
            catch (Exception)
            {
                // The window itself is enough.
            }
        }

        private void StopSound()
        {
            if (_player != null)
            {
                try { _player.Stop(); } catch (Exception) { }
                _player.Dispose();
                _player = null;
            }

            if (_beepTimer != null)
            {
                _beepTimer.Stop();
                _beepTimer.Dispose();
                _beepTimer = null;
            }

            if (_stopSoundTimer != null)
            {
                _stopSoundTimer.Stop();
                _stopSoundTimer.Dispose();
                _stopSoundTimer = null;
            }
        }

        // ------------------------------------------------------------------
        // Buttons
        // ------------------------------------------------------------------

        private void btnStop_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSnooze5_Click(object sender, EventArgs e)
        {
            Snooze(5);
        }

        private void btnSnooze30_Click(object sender, EventArgs e)
        {
            Snooze(30);
        }

        private void Snooze(int minutes)
        {
            try
            {
                AlarmStore.Add(DateTime.Now.AddMinutes(minutes), _alarm.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "تنظیم دوبارهٔ آلارم انجام نشد:\r\n" + ex.Message, "آلارم",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Close();
        }
    }
}
