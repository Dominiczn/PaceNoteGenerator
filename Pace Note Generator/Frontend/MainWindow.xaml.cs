using Pace_Note_Generator.Backend;
using Pace_Note_Generator.Backend.Database;
using Pace_Note_Generator.Frontend.UserControls.MainMenu;
using Pace_Note_Generator.Frontend.UserControls.Map;
using Pace_Note_Generator.Frontend.UserControls.Pacenotes;
using Pace_Note_Generator.Frontend.UserControls.Stages;
using System.Windows;

namespace Pace_Note_Generator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var mainMenu = new MainMenu();

            mainMenu.NewStageRequested += MainMenu_NewStageRequested;
            mainMenu.OpenStageRequested += MainMenu_OpenStageRequested;
            MainContent.Content = mainMenu;
        }

        private void MainMenu_NewStageRequested(object? sender, EventArgs e)
        {
            MainContent.Content = new MapView();
        }

        private void MainMenu_OpenStageRequested(object? sender, EventArgs e)
        {
            StageList stageList = new StageList();
            stageList.OpenStageRequested += StageList_OpenStageRequested;
            MainContent.Content = stageList;
        }

        private void StageList_OpenStageRequested(object? sender, int stageId)
        {
            MainContent.Content = new PacenotesView(DataAccess.GetPacenotes(stageId));
        }
    }
} 