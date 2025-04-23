using System;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace AiProjects {
    public partial class frmSpeakFromText : Form {
        SpeechSynthesizer synthesizer = new SpeechSynthesizer();
        public frmSpeakFromText() {
            InitializeComponent();
            lblRateValue.Text = $"%{tbRate.Value}";
            lblVolumValue.Text = $"%{tbVolume.Value}";
            // نمایش لیست صداهای نصب‌شده
            Console.WriteLine("لیست صداهای موجود:");
            foreach (var voice in synthesizer.GetInstalledVoices()) {
                Console.WriteLine($"- {voice.VoiceInfo.Name}");
            }

            // تنظیم صدای فارسی
            //synthesizer.SelectVoice("Microsoft Hoda"); // صدای فارسی (باید نصب باشد)

            //string text = "سلام! این یک آزمایش تبدیل متن به گفتار در زبان فارسی است.";
        }

        private void btnSpeaking_Click(object sender, EventArgs e) {
            if (txtText.Text == string.Empty)
                return;

            //synthesizer.Rate = -10;  // سرعت گفتار
            synthesizer.Volume = tbVolume.Value;  // میزان بلندی صدا
            synthesizer.Rate = tbRate.Value;  // سرعت گفتار

            string text = txtText.Text.Trim();
            synthesizer.Speak(text);
        }

        private void tbRate_Scroll(object sender, EventArgs e) {
            lblRateValue.Text = $"%{tbRate.Value}";
        }

        private void tbVolume_Scroll(object sender, EventArgs e) {
            lblVolumValue.Text = $"%{tbVolume.Value}";
        }
    }
}
