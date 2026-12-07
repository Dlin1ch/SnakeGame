using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace SnakeGame
{
    public partial class MainWindow : Window
    {
        private Snake? snake;
        private Food? food;
        private List<Obstacle>? obstacles;
        private DispatcherTimer gameTimer;
        private int fieldWidth = 16;
        private int fieldHeight = 16;
        private int score = 0;
        private Random rng = new Random();
        private bool isGameRunning = false;
        private RecordManager recordManager = new RecordManager();

        public MainWindow()
        {
            InitializeComponent();
            RecordText.Text = recordManager.GetRecord("Классический").ToString();
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(200);
            gameTimer.Tick += GameTimer_Tick;
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);

            if (!isGameRunning) return;

            
            if (e.Key == Key.Up || e.Key == Key.Down || e.Key == Key.Left || e.Key == Key.Right)
            {
                e.Handled = true; 

                if (e.Key == Key.Up && snake != null && snake.DirectionY != 1) { snake.DirectionX = 0; snake.DirectionY = -1; }
                else if (e.Key == Key.Down && snake != null && snake.DirectionY != -1) { snake.DirectionX = 0; snake.DirectionY = 1; }
                else if (e.Key == Key.Left && snake != null && snake.DirectionX != 1) { snake.DirectionX = -1; snake.DirectionY = 0; }
                else if (e.Key == Key.Right && snake != null && snake.DirectionX != -1) { snake.DirectionX = 1; snake.DirectionY = 0; }
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            GameCanvas.Children.Clear();
            score = 0;
            ScoreText.Text = "0";
            string mode = ModeComboBox.SelectedIndex == 0 ? "Классический" : "Усложненный";
            RecordText.Text = recordManager.GetRecord(mode).ToString();
            isGameRunning = true;

            snake = new Snake(fieldWidth / 2, fieldHeight / 2);
            food = new Food(rng.Next(0, fieldWidth), rng.Next(0, fieldHeight));

            obstacles = new List<Obstacle>();
            if (ModeComboBox.SelectedIndex == 1)
            {
                for (int i = 0; i < 5; i++)
                {
                    obstacles.Add(new Obstacle(rng.Next(0, fieldWidth), rng.Next(0, fieldHeight)));
                }
            }

            gameTimer.Start();
            DrawGame();
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (!isGameRunning || snake == null || food == null) return;
            MoveSnake();
            CheckCollisions();
            DrawGame();
        }

        private void MoveSnake()
        {
            Cell head = snake!.Body[0];
            int newX = head.X + snake.DirectionX;
            int newY = head.Y + snake.DirectionY;

            snake.Body.Insert(0, new Cell(newX, newY));

            if (newX == food!.Position.X && newY == food.Position.Y)
            {
                score++;
                ScoreText.Text = score.ToString();
                food = new Food(rng.Next(0, fieldWidth), rng.Next(0, fieldHeight));

                if (gameTimer.Interval.TotalMilliseconds > 50)
                {
                    gameTimer.Interval = TimeSpan.FromMilliseconds(gameTimer.Interval.TotalMilliseconds - 10);
                }
            }
            else
            {
                snake.Body.RemoveAt(snake.Body.Count - 1);
            }
        }

        private void CheckCollisions()
        {
            Cell head = snake!.Body[0];

            if (head.X < 0 || head.X >= fieldWidth || head.Y < 0 || head.Y >= fieldHeight)
            {
                GameOver("Вы врезались в стену!");
                return;
            }

            for (int i = 1; i < snake.Body.Count; i++)
            {
                if (head.IsEqual(snake.Body[i]))
                {
                    GameOver("Вы врезались в себя!");
                    return;
                }
            }

            if (obstacles != null)
            {
                foreach (var obs in obstacles)
                {
                    if (head.IsEqual(obs.Position))
                    {
                        GameOver("Вы врезались в препятствие!");
                        return;
                    }
                }
            }
        }

        private void GameOver(string message)
        {
            isGameRunning = false;
            gameTimer.Stop();

            string mode = ModeComboBox.SelectedIndex == 0 ? "Классический" : "Усложненный";
            recordManager.UpdateRecord(mode, score);
            RecordText.Text = recordManager.GetRecord(mode).ToString();

            MessageBox.Show(message, "Игра окончена", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DrawGame()
        {
            GameCanvas.Children.Clear();
            food!.Draw(GameCanvas);
            if (obstacles != null)
            {
                foreach (var obs in obstacles) obs.Draw(GameCanvas);
            }
            snake!.Draw(GameCanvas);
        }
    }
}