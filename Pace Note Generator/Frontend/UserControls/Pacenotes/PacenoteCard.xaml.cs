using Pace_Note_Generator.Backend;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Pace_Note_Generator.Frontend.UserControls.Pacenotes
{
   
    public partial class PacenoteCard : UserControl
    {
        public PacenoteCard()
        {
            InitializeComponent();
        }

        public void DisplayPacenote(Pacenote pacenote)
        {
            if (pacenote.Direction == Direction.Straight) { DisplayStraightPacenote(pacenote); }
            else { DisplayCornerPacenote(pacenote); }

            DisplayCornerModifier(pacenote);
        }

        private void DisplayStraightPacenote(Pacenote pacenote)
        {
            //TxtStraight.FontSize = pacenote.StraightLength >= 100 ? 400 : 500;
            if (pacenote.StraightLength <= 100) { TxtStraight.FontSize = 500; }
            else if (pacenote.StraightLength > 100 && pacenote.StraightLength < 1000) { TxtStraight.FontSize = 400; }
            else { TxtStraight.FontSize = 300; }

            TxtStraight.Text = $"{pacenote.StraightLength}";

            ImgCorner.Visibility = Visibility.Hidden;
            TxtStraight.Visibility = Visibility.Visible;
            ImgStraightBorder.Visibility = Visibility.Visible;
        }

        private void DisplayCornerPacenote(Pacenote pacenote)
        {
            ImgCorner.Source = new BitmapImage(new Uri($"/Frontend/UserControls/Images/{pacenote.CornerSeverity}{pacenote.Direction}.png", UriKind.Relative));

            ImgStraightBorder.Visibility = Visibility.Hidden;
            TxtStraight.Visibility = Visibility.Hidden;
            ImgCorner.Visibility = Visibility.Visible;
        }

        private void DisplayCornerModifier(Pacenote pacenote)
        {
            DisplayHazards(pacenote);
            DisplayTightensWidens(pacenote);
            DisplayLong(pacenote);
        }

        private void DisplayTightensWidens(Pacenote pacenote)
        {
            if (pacenote.Tightens || pacenote.Widens)
            {
                TxtModifierTW.Text = pacenote.Tightens ? "T" : "W";

                BrdModifierTW.Visibility = Visibility.Visible;
            }

            else
            {
                BrdModifierTW.Visibility = Visibility.Hidden;
            }
        }

        private void DisplayLong(Pacenote pacenote)
        {
            if (pacenote.IsLong) { BrdModifierLong.Visibility = Visibility.Visible; }

            else { BrdModifierLong.Visibility = Visibility.Hidden; }
        }

        private void DisplayHazards(Pacenote pacenote)
        {
            if (pacenote.Hazards.Count > 0)
            {
                TxtHazard.Text = pacenote.Hazards[0];
                BrdHazard.Visibility = Visibility.Visible;
            }
            else { BrdHazard.Visibility = Visibility.Hidden; }
        }
    }
}
