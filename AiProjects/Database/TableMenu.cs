using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiProjects.Database
{
    public class TableMenu
    {
        public IList<ButtonItem> GetMenu()
        {
            var lst = new List<ButtonItem>();
            lst.Add(new ButtonItem()
            {
                Id = 1,
                ParentId = 0,
                ButtonText = "Tools",
                ButtonName = "btnTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1
            });

            lst.Add(new ButtonItem()
            {
                Id = 17,
                ParentId = 1,
                ButtonText = "Text",
                ButtonName = "btnTextTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1
            });

            lst.Add(new ButtonItem()
            {
                Id = 18,
                ParentId = 1,
                ButtonText = "Utility",
                ButtonName = "btnUtilityTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1
            });

            lst.Add(new ButtonItem()
            {
                Id = 19,
                ParentId = 1,
                ButtonText = "Picture",
                ButtonName = "btnPictureTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1
            });

            lst.Add(new ButtonItem()
            {
                Id = 2,
                ParentId = 17,
                ButtonText = "Text To Speak",
                ButtonName = "btnTextToSpeak",
                FormName = "frmSpeakFromText",
                ButtonImage = Properties.Resources.add,
                SortOrder = 2
            });

            lst.Add(new ButtonItem()
            {
                Id = 3,
                ParentId = 18,
                ButtonText = "Runtime Compile",
                ButtonName = "btnRuntimeCompile",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 3
            });

            lst.Add(new ButtonItem()
            {
                Id = 4,
                ParentId = 17,
                ButtonText = "ExportTextFromImage",
                ButtonName = "btnExportTextFromImage",
                FormName = "frmExportTextFromImage",
                ButtonImage = Properties.Resources.add,
                SortOrder = 4
            });

            lst.Add(new ButtonItem()
            {
                Id = 5,
                ParentId = 18,
                ButtonText = "Monitoring",
                ButtonName = "btnMonitoring",
                FormName = "frmMonitoring",
                ButtonImage = Properties.Resources.add,
                SortOrder = 5
            });

            lst.Add(new ButtonItem()
            {
                Id = 6,
                ParentId = 1,
                ButtonText = "Game",
                ButtonName = "btnGame",
                FormName = "frmGame",
                ButtonImage = Properties.Resources.add,
                SortOrder = 6
            });

            lst.Add(new ButtonItem()
            {
                Id = 7,
                ParentId = 19,
                ButtonText = "Pazzle",
                ButtonName = "btnPazzle",
                FormName = "frmPazzle",
                ButtonImage = Properties.Resources.add,
                SortOrder = 7
            });

            lst.Add(new ButtonItem()
            {
                Id = 8,
                ParentId = 18,
                ButtonText = "Fan",
                ButtonName = "btnFan",
                FormName = "frmFan",
                ButtonImage = Properties.Resources.add,
                SortOrder = 8
            });

            lst.Add(new ButtonItem()
            {
                Id = 9,
                ParentId = 19,
                ButtonText = "ImageEnhancement",
                ButtonName = "btnImageEnhancement",
                FormName = "frmImageEnhancement",
                ButtonImage = Properties.Resources.add,
                SortOrder = 9
            });

            lst.Add(new ButtonItem()
            {
                Id = 10,
                ParentId = 18,
                ButtonText = "Date Piker",
                ButtonName = "btnPersianDatePiker",
                FormName = "frmPersianDatePiker",
                ButtonImage = Properties.Resources.add,
                SortOrder = 10
            });

            lst.Add(new ButtonItem()
            {
                Id = 11,
                ParentId = 18,
                ButtonText = "Rounder",
                ButtonName = "btnRounder",
                FormName = "frmRounder",
                ButtonImage = Properties.Resources.add,
                SortOrder = 11
            });

            lst.Add(new ButtonItem()
            {
                Id = 12,
                ParentId = 17,
                ButtonText = "Speak From Text",
                ButtonName = "btnSpeakFromText",
                FormName = "frmSpeakFromText",
                ButtonImage = Properties.Resources.add,
                SortOrder = 12
            });

            lst.Add(new ButtonItem()
            {
                Id = 13,
                ParentId = 18,
                ButtonText = "Analog Clock",
                ButtonName = "btnAnalogClock",
                FormName = "frmAnalogClock",
                ButtonImage = Properties.Resources.add,
                SortOrder = 13
            });

            lst.Add(new ButtonItem()
            {
                Id = 14,
                ParentId = 19,
                ButtonText = "Picture To Character",
                ButtonName = "btnPicToChar",
                FormName = "frmPictureToCharacter",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1
            });

            lst.Add(new ButtonItem()
            {
                Id = 15,
                ParentId = 0,
                ButtonText = "Help",
                ButtonName = "btnHelp",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1
            });

            lst.Add(new ButtonItem()
            {
                Id = 16,
                ParentId = 15,
                ButtonText = "About Me",
                ButtonName = "btnAboutMe",
                FormName = "frmAboutMe",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1
            });

            return lst;
        }
    }
}
