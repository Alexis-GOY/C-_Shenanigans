using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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
        public const double WINDOW_MEDIUM_WIDTH = 640;
        public const double WINDOW_MEDIUM_HEIGHT = 480;
        public const uint BOARD_MEDIUM_WIDTH_LENGHT = 18;
        public const uint BOARD_MEDIUM_HEIGHT_LENGHT = 14;
        public const uint BOARD_MEDIUM_BOMB_NUMBER = 40;


        #region private variable

        //main zone
        private Grid mainGrid;
        private RowDefinition menu;
        private RowDefinition gameBoard;

        // Board
        private Grid boardGrid;
        private RowDefinitionCollection gameBoardRow;
        private ColumnDefinitionCollection gameBoardCol;

        private Model model;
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

            /* mainGrid = new Grid
             {
                 Width = WINDOW_MEDIUM_WIDTH,
                 Height = WINDOW_MEDIUM_HEIGHT,
                 ShowGridLines = true
             };


             // Define the Rows
             GridLength menuHeight = new GridLength(2, GridUnitType.Star);
             GridLength gameBoardHeight = new GridLength(14, GridUnitType.Star);

             menu = new RowDefinition { Height = menuHeight };
             gameBoard = new RowDefinition { Height = gameBoardHeight};
             mainGrid.RowDefinitions.Add(menu);
             mainGrid.RowDefinitions.Add(gameBoard);
            */

            model = new Model();

            boardGrid = new Grid
            {
                ShowGridLines = false
            };

            int number = 1;

            for (int y = 0; y < BOARD_MEDIUM_HEIGHT_LENGHT; y++)
            {
                boardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }
            for (int x = 0; x < BOARD_MEDIUM_WIDTH_LENGHT; x++)
            {
                boardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            int test = 0;


            for (int y = 0; y < BOARD_MEDIUM_HEIGHT_LENGHT; y++)
            {
                for (int x = 0; x < BOARD_MEDIUM_WIDTH_LENGHT; x++)
                {
                    Button button = new Button
                    {
                        Content = number.ToString(),
                    };


                    Tile tile = model.getTile(y, x);
                    if (tile.Bomb)
                    {
                        button.Background = Brushes.Red;
                        test++;
                    }

                    button.Click += Tile_Click;

                    Grid.SetRow(button, y);
                    Grid.SetColumn(button, x);
                    boardGrid.Children.Add(button);

                    number++;
                }
            }

            //mainGrid.RowDefinitions.Add(boardGrid);

            // Add the Grid as the Content of the Parent Window Object
            this.Content = boardGrid;
            this.Show();
        }





        #region event

        private void Tile_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            uint col = (uint)Grid.GetColumn(button); //this just returns 0
            uint row = (uint)Grid.GetRow(button);  //this just returns 0

            uint id = ((row * BOARD_MEDIUM_WIDTH_LENGHT) + col) + 1; //id start at 1 not 0
            button.Content =  "";
        }

        #endregion


        #region Model

        public class Model
        {
            private List<List<Tile>> board;

            public Model()
            {
                //select Bomb placement
                uint remain = BOARD_MEDIUM_BOMB_NUMBER;
                List<uint> bombId = new List<uint>();

                
                int maxId = (int)(BOARD_MEDIUM_HEIGHT_LENGHT * BOARD_MEDIUM_WIDTH_LENGHT);
                Random rnd = new Random();

                while (remain > 0)
                {
                    uint selectId = (uint)rnd.Next(maxId);
                    if (!bombId.Contains(selectId))
                    {
                        bombId.Add(selectId);
                        remain--;
                    }
                }

                board = new List<List<Tile>>();
                for (uint y = 0; y < BOARD_MEDIUM_HEIGHT_LENGHT; y++)
                {
                    List<Tile> row = new List<Tile>();
                    for (uint x = 0; x < BOARD_MEDIUM_WIDTH_LENGHT; x++)
                    {
                        bool bomb = false;
                        uint id = ((y * BOARD_MEDIUM_WIDTH_LENGHT) + x);
                        
                        if (bombId.Contains(id))
                        {  
                            bomb = true;
                            bombId.Remove(id);
                        }
                            
                        Tile tile = new Tile(y,x,bomb);
                        row.Add(tile);
                    }
                    board.Add(row);
                }
            }

            public Tile getTile(int y, int x)
            {
                return board[y][x];
            }

        }

        public class Tile
        {
            private uint col;
            private uint row;
            private bool bomb;

            private uint neighbor;

            public Tile(uint row, uint col, bool bomb = false)
            {
                this.row = row;
                this.col = col;
                this.bomb = bomb;
            }

            public uint Col { get => col; }
            public uint Row { get => row; }
            public bool Bomb { get => bomb; }
        }
        #endregion

    }
    

}
