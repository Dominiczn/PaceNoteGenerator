using Pace_Note_Generator.Backend.Database;
using Pace_Note_Generator.Backend.Models;
using System.Windows;
using System.Windows.Controls;

namespace Pace_Note_Generator.Frontend.UserControls.Stages
{
    public partial class StageList : UserControl
    {
        public event EventHandler? HomeRequested;

        public StageList()
        {
            InitializeComponent();

            LvStages.ItemsSource = DataAccess.GetStages();
        }

        public event EventHandler<int>? OpenStageRequested;

        private void BtnDeleteStage_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (LvStages.SelectedItem is Stage stage)
            {
                MessageBoxResult result = MessageBox.Show($"Delete '{stage.Name}'? This cant be undone.", "Delete Stage", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    DataAccess.DeleteStage(stage.StageId);
                    LvStages.ItemsSource = DataAccess.GetStages();
                }
            }
        }

        private void BtnOpenStage_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if (LvStages.SelectedItem is Stage stage)
            {
                OpenStageRequested?.Invoke(this, stage.StageId);
            }
        }

        private void BtnHome_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            HomeRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
