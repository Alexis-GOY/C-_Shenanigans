using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MineSweeper
{
    /// <summary>
    /// Logique d'interaction pour MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        #region static variable
            static double WINDOW_MEDIUM_WIDTH = 640;
            static double WINDOW_MEDIUM_HEIGHT = 480;
        #endregion


        #region private variable

        //main zone
        private Grid mainGrid;
        private RowDefinition menu;
        private RowDefinition gameBoard;
        
        // Board
        private RowDefinition gameBoardRow;
        private ColumnDefinition gameBoardCol;

        #endregion


        public MainWindow()
        {
            InitializeComponent();

            //Create the View of the app
            InitializeView();
        }

        private void InitializeView()
        {
            this.Title = "Mine Sweeper";
            this.Width = WINDOW_MEDIUM_WIDTH;
            this.Height = WINDOW_MEDIUM_HEIGHT;
            this.ResizeMode = ResizeMode.NoResize;

            mainGrid = new Grid();
            mainGrid.Width = WINDOW_MEDIUM_WIDTH;
            mainGrid.Height = WINDOW_MEDIUM_HEIGHT; 
            mainGrid.ShowGridLines = true;

            // Define the Rows
            GridLength menuHeight = new GridLength(2, GridUnitType.Star);
            GridLength gameBoardHeight = new GridLength(14, GridUnitType.Star);

            menu = new RowDefinition { Height = menuHeight };
            gameBoard = new RowDefinition { Height = gameBoardHeight};
            mainGrid.RowDefinitions.Add(menu);
            mainGrid.RowDefinitions.Add(gameBoard);

            // Add the Grid as the Content of the Parent Window Object
            this.Content = mainGrid;
            this.Show();
        }

    }
}
