using System.Collections.Generic;
namespace AiProjects.Database
{
    public class TableMenu
    {
        public IList<ManuModel> tbMenu()
        {
            var lst = new List<ManuModel>();
            lst.Add(new ManuModel()
            {
                Id = 1,
                ParentId = 0,
                ButtonText = "Tools",
                ButtonName = "btnTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 17,
                ParentId = 1,
                ButtonText = "Text",
                ButtonName = "btnTextTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 18,
                ParentId = 1,
                ButtonText = "Utility",
                ButtonName = "btnUtilityTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 19,
                ParentId = 1,
                ButtonText = "Picture",
                ButtonName = "btnPictureTools",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 2,
                ParentId = 17,
                ButtonText = "Text To Speak",
                ButtonName = "btnTextToSpeak",
                FormName = "frmSpeakFromText",
                ButtonImage = Properties.Resources.add,
                SortOrder = 2,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 3,
                ParentId = 18,
                ButtonText = "Runtime Compile",
                ButtonName = "btnRuntimeCompile",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 3,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 4,
                ParentId = 17,
                ButtonText = "ExportTextFromImage",
                ButtonName = "btnExportTextFromImage",
                FormName = "frmExportTextFromImage",
                ButtonImage = Properties.Resources.add,
                SortOrder = 4,
                IsAllowed = false
            });

            lst.Add(new ManuModel()
            {
                Id = 5,
                ParentId = 18,
                ButtonText = "Monitoring",
                ButtonName = "btnMonitoring",
                FormName = "frmMonitoring",
                ButtonImage = Properties.Resources.add,
                SortOrder = 5,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 7,
                ParentId = 6,
                ButtonText = "Pazzle",
                ButtonName = "btnPazzle",
                FormName = "frmPazzle",
                ButtonImage = Properties.Resources.add,
                SortOrder = 7,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 8,
                ParentId = 18,
                ButtonText = "Fan",
                ButtonName = "btnFan",
                FormName = "frmFan",
                ButtonImage = Properties.Resources.add,
                SortOrder = 8,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 9,
                ParentId = 19,
                ButtonText = "ImageEnhancement",
                ButtonName = "btnImageEnhancement",
                FormName = "frmImageEnhancement",
                ButtonImage = Properties.Resources.add,
                SortOrder = 9,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 10,
                ParentId = 18,
                ButtonText = "Date Piker",
                ButtonName = "btnPersianDatePiker",
                FormName = "frmPersianDatePiker",
                ButtonImage = Properties.Resources.add,
                SortOrder = 10,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 11,
                ParentId = 6,
                ButtonText = "Rounder",
                ButtonName = "btnRounder",
                FormName = "frmRounder",
                ButtonImage = Properties.Resources.add,
                SortOrder = 11,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 12,
                ParentId = 17,
                ButtonText = "Speak From Text",
                ButtonName = "btnSpeakFromText",
                FormName = "frmSpeakFromText",
                ButtonImage = Properties.Resources.add,
                SortOrder = 12,
                IsAllowed = false
            });

            lst.Add(new ManuModel()
            {
                Id = 13,
                ParentId = 18,
                ButtonText = "Analog Clock",
                ButtonName = "btnAnalogClock",
                FormName = "frmAnalogClock",
                ButtonImage = Properties.Resources.add,
                SortOrder = 13,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 14,
                ParentId = 19,
                ButtonText = "Picture To Character",
                ButtonName = "btnPicToChar",
                FormName = "frmPictureToCharacter",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 15,
                ParentId = 0,
                ButtonText = "Help",
                ButtonName = "btnHelp",
                FormName = "",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 16,
                ParentId = 15,
                ButtonText = "About Me",
                ButtonName = "btnAboutMe",
                FormName = "frmAboutMe",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 6,
                ParentId = 1,
                ButtonText = "Game",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 20,
                ParentId = 1,
                ButtonText = "Ai Chatbot",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                FormName = "frmAiChatbot",
                ButtonName = "btnAiChatbot",
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 21,
                ParentId = 1,
                ButtonText = "Chatbot",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                FormName = "",
                ButtonName = "btnChatbot",
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 22,
                ParentId = 21,
                ButtonText = "My Document Chatbot",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                FormName = "frmMyDocumentChatbot_New",
                ButtonName = "btnMyDocumentChatbot_New",
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 23,
                ParentId = 21,
                ButtonText = "SystemPromptEditor",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                FormName = "frmSystemPromptEditor",
                ButtonName = "btnSystemPromptEditor",
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 24,
                ParentId = 21,
                ButtonText = "Rag Database",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                FormName = "frmQdrantBrowser",
                ButtonName = "btnQdrantBrowser",
                IsAllowed = true
            });

            lst.Add(new ManuModel()
            {
                Id = 25,
                ParentId = 21,
                ButtonText = "Role Assistant",
                ButtonImage = Properties.Resources.add,
                SortOrder = 1,
                FormName = "frmRoleAssistant",
                ButtonName = "btnRoleAssistant",
                IsAllowed = true
            });

            return lst;
        }
    }
}
