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

            int id = 0;

            for (int y = 0; y < BOARD_MEDIUM_HEIGHT_LENGHT; y++)
            {
                boardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            }
            for (int x = 0; x < BOARD_MEDIUM_WIDTH_LENGHT; x++)
            {
                boardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            for (int y = 0; y < BOARD_MEDIUM_HEIGHT_LENGHT; y++)
            {
                for (int x = 0; x < BOARD_MEDIUM_WIDTH_LENGHT; x++)
                {
                    Button button = new Button();

                    Tile tile = model.getTile(y, x);
                    int countBomb = 0;
                    if (!tile.Bomb)
                    {
                        for (int row = (y - 1); row <= (y + 1); row++)
                        {
                            for (int col = (x - 1); col <= (x + 1); col++)
                            {
                                if (!(row < 0 || col < 0 || BOARD_MEDIUM_HEIGHT_LENGHT <= row || BOARD_MEDIUM_WIDTH_LENGHT <= col)) // not (out of board)
                                {
                                    if (model.getTile(row, col).Bomb)
                                        countBomb++;
                                }
                            }
                        }

                        tile.Neighbor = countBomb;
                    }
                    else
                    {
                        tile.Neighbor = -1;
                    }

                    button.Background = Brushes.LightGray;
                    //button.Content = tile.Neighbor;
                    button.Click += TileClickValidation;
                    button.MouseRightButtonUp += TileClickMark;

                    Grid.SetRow(button, y);
                    Grid.SetColumn(button, x);
                    boardGrid.Children.Insert(id, button);
                    //button.Content = boardGrid.Children.IndexOf(button);

                    id++;
                }
            }

            //mainGrid.RowDefinitions.Add(boardGrid);

            // Add the Grid as the Content of the Parent Window Object
            this.Content = boardGrid;
            this.Show();
        }





        #region event

        private void TileClickValidation(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            if (button.Background == Brushes.LightGray || button.Background == Brushes.Yellow) // once clicked no point doing it again
            {
                int col = Grid.GetColumn(button);
                int row = Grid.GetRow(button);
                uint id = (((uint)row * BOARD_MEDIUM_WIDTH_LENGHT) + (uint)col) + 1; //id start at 1 not 0

                Tile tile = model.getTile(row, col);
                if (tile.Bomb)
                {
                    button.Background = Brushes.Red;
                    button.Content = "BOOM";
                }
                else
                {
                    button.Background = Brushes.Green;
                    button.Content = tile.Neighbor;
                    if (tile.Neighbor == 0)
                    {
                        List<Tile> toCheck = new List<Tile>();
                        toCheck.Add(tile);
                        RevealAllSafeTileAround(ref toCheck);
                    }
                }
            }
        }

        private void TileClickMark(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            if (button.Background == Brushes.LightGray) // not marked
            {
                button.Background = Brushes.Yellow;
                button.Content = "B";
            }
            else if ((string)button.Content == "B")
            {
                button.Background = Brushes.Yellow;
                button.Content = "?";
            }
            else if ((string)button.Content == "?")
            {
                button.Background = Brushes.LightGray;
                button.Content = "";
            }



        }

        private void RevealAllSafeTileAround(ref List<Tile> toCheck)
        {
            while (toCheck.Count > 0)
            {
                Tile tile = toCheck[0];
                for (int row = ((int)tile.Row - 1); row <= ((int)tile.Row + 1); row++)
                {
                    for (int col = ((int)tile.Col - 1); col <= ((int)tile.Col + 1); col++)
                    {
                        if (!(row < 0 || col < 0 || BOARD_MEDIUM_HEIGHT_LENGHT <= row || BOARD_MEDIUM_WIDTH_LENGHT <= col)) // not (out of board)
                        {
                            int idTile = (row * (int)BOARD_MEDIUM_WIDTH_LENGHT) + col;
                            Button button = boardGrid.Children[idTile] as Button;
                            int colToCheck = Grid.GetColumn(button);
                            int rowToCheck = Grid.GetRow(button);
                            Tile tileToCheck = model.getTile(rowToCheck, colToCheck);

                            if (button.Background == Brushes.LightGray || button.Background == Brushes.Yellow) // once clicked no point doing it again
                            {
                                button.Background = Brushes.Green;
                                button.Content = tileToCheck.Neighbor;
                                if (tileToCheck.Neighbor == 0) // another safe tile
                                {
                                    toCheck.Add(model.getTile(row, col));
                                }
                            }
                        }
                    }
                }
                toCheck.RemoveAt(0);
            }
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

            public Tile getTile(int row, int col)
            {
                return board[row][col];
            }

        }

        public class Tile
        {
            private uint col;
            private uint row;
            private bool bomb;
            private int neighbor;

            public Tile(uint row, uint col, bool bomb = false)
            {
                this.row = row;
                this.col = col;
                this.bomb = bomb;
                this.neighbor = 0;
            }

            public uint Col { get => col; }
            public uint Row { get => row; }
            public bool Bomb { get => bomb; }
            public int Neighbor { get => neighbor; set { neighbor = value; } }
        }
        #endregion

    }
    

}
