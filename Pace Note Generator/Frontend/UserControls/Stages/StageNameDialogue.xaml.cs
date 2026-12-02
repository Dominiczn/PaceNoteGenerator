using System.Windows;
using System.Windows.Controls;
using Pace_Note_Generator.Backend.Models;
using Pace_Note_Generator.Backend.Database;

namespace Pace_Note_Generator.Frontend.UserControls.Stages
{
   public partial class StageNameDialogue : UserControl
    {
        public string StageName { get { return TxtName.Text.Trim(); } }
        public string StageDescription { get { return TxtDescription.Text.Trim(); } }

        public StageNameDialogue()
        {
            InitializeComponent();
        }

        public event EventHandler? ClosePopupRequested;
        public event EventHandler? SaveStage;

        private void BtnCloseNewStagePopup_Click(object sender, RoutedEventArgs e)
        {
            ClosePopupRequested?.Invoke(this, EventArgs.Empty);
            ResetNewStageFields();
        }

        private void BtnSaveStage_Click(object sender, RoutedEventArgs e)
        {
            string name = TxtName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                TxtNameErrorMessage.Text = "Please enter a name for this stage";
                return;
            }

            foreach (Stage stage in DataAccess.GetStages())
            {
                if (stage.Name.ToUpper() == name.ToUpper())
                {
                    TxtNameErrorMessage.Text = "A stage with this name already exists";
                    return;
                }
            }

            TxtNameErrorMessage.Text = "";
            SaveStage?.Invoke(this, EventArgs.Empty);
        }

        public void ResetNewStageFields()
        {
            TxtName.Clear();
            TxtDescription.Clear();
            TxtNameErrorMessage.Text = string.Empty;
        }
    }
}
