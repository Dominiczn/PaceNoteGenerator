using Pace_Note_Generator.Backend.Database;
using Pace_Note_Generator.Backend.Models;
using System.Windows.Controls;

namespace Pace_Note_Generator.Frontend.UserControls.Stages
{
    public partial class StageList : UserControl
    {
       public StageList()
        {
            InitializeComponent();

            LvStages.ItemsSource = DataAccess.GetStages();
        }

        public event EventHandler<int>? OpenStageRequested;

        private void BtnDeleteStage_Click(object sender, System.Windows.RoutedEventArgs e)
        {

        }

        private void BtnOpenStage_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (LvStages.SelectedItem is Stage stage)
            {
                OpenStageRequested?.Invoke(this, stage.StageId);
            }
        }
    }
}
