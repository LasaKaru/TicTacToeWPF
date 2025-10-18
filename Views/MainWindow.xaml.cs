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
using System.Windows.Shapes;
using TicTacToeWPF.Controllers;
using TicTacToeWPF.Models;

namespace TicTacToeWPF.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    // Note: This class acts as the main Controller/View liaison
    public partial class MainWindow : Window
    {
        private GameController _controller;
        private Button[,] _boardButtons;

        public MainWindow()
        {
            InitializeComponent();
            InitializeBoardButtons();

            _controller = new GameController();
            SubscribeToControllerEvents();

            // Start the game right away
            _controller.StartNewGame();
        }

        private void InitializeBoardButtons()
        {
            _boardButtons = new Button[3, 3]
            {
                { B_0_0, B_0_1, B_0_2 },
                { B_1_0, B_1_1, B_1_2 },
                { B_2_0, B_2_1, B_2_2 }
            };
        }

        private void SubscribeToControllerEvents()
        {
            _controller.BoardUpdated += OnBoardUpdated;
            _controller.GameStatusUpdated += OnGameStatusUpdated;
            _controller.GameFinished += OnGameFinished;
        }

        // --- Controller Event Handlers (UI Updates) ---

        private void OnBoardUpdated(int row, int col, CellState mark)
        {
            // 💡 FIX: Ensure the UI update happens on the UI thread
            Dispatcher.Invoke(() =>
            {
                _boardButtons[row, col].Content = mark.ToString();
                _boardButtons[row, col].IsEnabled = false;
            });
        }

        private void OnGameStatusUpdated(string message)
        {
            // 💡 FIX: Ensure the UI update happens on the UI thread
            Dispatcher.Invoke(() =>
            {
                StatusTextBlock.Text = message;
            });
        }

        private void OnGameFinished(CellState winner)
        {
            // 💡 FIX: Ensure the UI update happens on the UI thread
            Dispatcher.Invoke(() =>
            {
                // Disable all buttons when the game ends
                foreach (var button in _boardButtons)
                {
                    button.IsEnabled = false;
                }
            });
        }

        // --- View Event Handlers (Input to Controller) ---

        private void Cell_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = (Button)sender;
            string name = clickedButton.Name; // e.g., "B_1_2"

            // Extract row and column from the button name (B_Row_Col)
            int row = int.Parse(name.Split('_')[1]);
            int col = int.Parse(name.Split('_')[2]);

            // 1. Process Human Move
            _controller.ProcessHumanMove(row, col);

            // 2. If it's now the AI's turn, trigger the AI move
            // This is wrapped in a Task.Run to prevent the UI from freezing during the Minimax calculation.
            if (_controller.CurrentPlayer == Player.AI)
            {
                // Temporarily disable buttons while AI thinks
                SetAllButtonsEnabled(false);

                // Use Task.Delay to simulate thinking time (optional, but good UX)
                Task.Run(async () =>
                {
                    // Optional: Simulate thinking time
                    await Task.Delay(500);

                    // 1. AI Logic runs on the background thread (where it should be)
                    _controller.ProcessAIMove();

                    // 2. Now, tell the UI thread to re-enable buttons after the AI move is done.
                    // The BoardUpdated event inside ProcessAIMove already handled the UI update via Dispatcher,
                    
                    Dispatcher.Invoke(() =>
                    {
                        if (_controller.CurrentPlayer == Player.Human)
                        {
                            SetAllButtonsEnabled(true);
                        }
                    });
                });
            }
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            _controller.StartNewGame();

            // Reset the UI board
            foreach (var button in _boardButtons)
            {
                button.Content = string.Empty;
                button.IsEnabled = true;
            }
        }

        private void SetAllButtonsEnabled(bool isEnabled)
        {
            foreach (var button in _boardButtons)
            {
                // Only re-enable empty cells
                if (isEnabled && button.Content.ToString() != "X" && button.Content.ToString() != "O")
                {
                    button.IsEnabled = true;
                }
                else if (!isEnabled)
                {
                    button.IsEnabled = false;
                }
            }
        }
    }
}
