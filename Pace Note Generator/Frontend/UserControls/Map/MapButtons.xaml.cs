using System.Windows;
using System.Windows.Controls;

namespace Pace_Note_Generator.Frontend.UserControls.Map
{
    public partial class MapButtons : UserControl
    {
        public MapButtons()
        {
            InitializeComponent();
            SetGenerateEnabled(false);
        }

        public event EventHandler? CheckpointAdded;
        public event EventHandler? CheckpointRemoved;
        public event EventHandler? CalculateRoute;
        public event EventHandler? CreateStage;
        public event EventHandler? HomeRequested;

        public void SetGenerateEnabled(bool enabled)
        {
            BtnCreateStage.IsEnabled = enabled;

            if (enabled ) { BrdCreateStage.ClearValue(OpacityProperty); }
            else { BrdCreateStage.Opacity = 0.4; }
        }

        private void BtnAddCheckpoint_Click(object sender, RoutedEventArgs e)
        {
            CheckpointAdded?.Invoke(this, EventArgs.Empty);
        }

        private void BtnRemoveCheckpoint_Click(object sender, RoutedEventArgs e)
        {
            CheckpointRemoved?.Invoke(this, EventArgs.Empty);
        }

        private void BtnCalculateRoute_Click(object sender, RoutedEventArgs e)
        {
            CalculateRoute?.Invoke(this, EventArgs.Empty);
        }

        private void BtnCreateStage_Click(object sender, RoutedEventArgs e)
        {
            CreateStage?.Invoke(this, EventArgs.Empty);
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            HomeRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
