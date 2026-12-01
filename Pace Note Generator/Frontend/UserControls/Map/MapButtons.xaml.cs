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
        public event EventHandler? GeneratePacenotes;

        public void SetGenerateEnabled(bool enabled)
        {
            BtnGeneratePacenotes.IsEnabled = enabled;

            if (enabled ) { BrdGeneratePacenotes.ClearValue(OpacityProperty); }
            else { BrdGeneratePacenotes.Opacity = 0.4; }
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

        private void BtnGeneratePacenotes_Click(object sender, RoutedEventArgs e)
        {
            GeneratePacenotes?.Invoke(this, EventArgs.Empty);
        }
    }
}
