using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects {
    public partial class frmPersianDatePiker : Form {
        private MonthCalendar persianCalendar;
        private List<DateTime> holidays;

        public frmPersianDatePiker() {
            InitializeComponent();

            // ایجاد تقویم
            persianCalendar = new MonthCalendar {
                MaxSelectionCount = 1, // انتخاب یک روز
                Location = new Point(20, 20),
                ShowToday = true,
                ShowTodayCircle = true
            };

            // اضافه کردن به فرم
            this.Controls.Add(persianCalendar);

            // تنظیم تعطیلات
            InitializeHolidays();

            // مشخص کردن تعطیلات
            persianCalendar.DateChanged += HighlightHolidays;
        }

        private void InitializeHolidays() {
            // تعریف تعطیلات (نمونه: 1 فروردین و 12 بهمن)
            holidays = new List<DateTime>
            {
                new DateTime(1404, 1, 1, new PersianCalendar()), // نوروز
                new DateTime(1404, 1, 2, new PersianCalendar()), // نوروز
                new DateTime(1404, 1, 3, new PersianCalendar()), // نوروز
                new DateTime(1404, 11, 22, new PersianCalendar()) // پیروزی انقلاب
            };
        }

        private void HighlightHolidays(object sender, EventArgs e) {
            foreach (DateTime holiday in holidays) {
                DateTime selected = persianCalendar.SelectionStart;
                PersianCalendar pc = new PersianCalendar();

                if (pc.GetYear(selected) == pc.GetYear(holiday) &&
                    pc.GetMonth(selected) == pc.GetMonth(holiday) &&
                    pc.GetDayOfMonth(selected) == pc.GetDayOfMonth(holiday)) {
                    MessageBox.Show($"این روز تعطیل است: {selected.ToShortDateString()}");
                }
            }
        }
    }
}
