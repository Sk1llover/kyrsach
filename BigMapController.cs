using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Runtime.Serialization.Formatters.Binary;

namespace Minesweeper.Controllers
{
    public static class BigMapController
    {
        public const int mapSize = 16;
        public const int cellSize = 50;

        private static int bombsCount = 40;
        private static int flagsCount = 0;
        private static Label flagsLabel;

        public static int[,] map = new int[mapSize, mapSize];
        public static Button[,] buttons = new Button[mapSize, mapSize];
        public static Image sprite;

        private static bool FirstStep;
        private static Point FirstCoord;

        private static System.Windows.Forms.Timer gameTimer;
        private static int secondsPassed = 0;
        private static int Clicks = 0;
        private static Label timerLabel;
        private static Label ClicksLabel;

        public static Form form;
        public enum CellState { Closed, Opened, Flagged }

        public static CellState[,] cellStates = new CellState[mapSize, mapSize];

        private static void MapSizeConf(Form current)
        {
            current.Width = mapSize * cellSize + 18;
            current.Height = (mapSize + 1) * cellSize + 40;
        }

        public static void initialization(Form current)
        {
            current.StartPosition = FormStartPosition.CenterScreen;
            StopTimer();
            form = current;
            flagsCount = 0;
            FirstStep = true;
            secondsPassed = 0;

            for (int i = 0; i < mapSize; i++)
                for (int j = 0; j < mapSize; j++)
                    cellStates[i, j] = CellState.Closed;

            sprite = Properties.Resources.tiles;

            current.Controls.Clear();

            flagsLabel = new Label();
            flagsLabel.Text = $"Флаги: {flagsCount}/{bombsCount}";
            flagsLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            flagsLabel.ForeColor = Color.Black;
            flagsLabel.BackColor = Color.LightGray;
            flagsLabel.AutoSize = false;
            flagsLabel.Size = new Size(150, 30);
            flagsLabel.TextAlign = ContentAlignment.MiddleCenter;
            flagsLabel.Location = new Point(10, 10);
            current.Controls.Add(flagsLabel);

            timerLabel = new Label();
            timerLabel.Text = "00:00";
            timerLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            timerLabel.ForeColor = Color.Black;
            timerLabel.BackColor = Color.LightGray;
            timerLabel.AutoSize = false;
            timerLabel.Size = new Size(80, 30);
            timerLabel.TextAlign = ContentAlignment.MiddleCenter;
            timerLabel.Location = new Point(flagsLabel.Right + 10, 10);
            current.Controls.Add(timerLabel);

            ClicksLabel = new Label();
            ClicksLabel.Text = "Нажатия:";
            ClicksLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            ClicksLabel.ForeColor = Color.Black;
            ClicksLabel.BackColor = Color.LightGray;
            ClicksLabel.AutoSize = false;
            ClicksLabel.Size = new Size(150, 30);
            ClicksLabel.TextAlign = ContentAlignment.MiddleCenter;
            ClicksLabel.Location = new Point(timerLabel.Right + 10, 10);
            current.Controls.Add(ClicksLabel);

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;

            MapInitialization();
            ButtonsInitialization(current);
            MapSizeConf(current);
        }

        private static void GameTimer_Tick(object sender, EventArgs e)
        {
            secondsPassed++;
            int minutes = secondsPassed / 60;
            int seconds = secondsPassed % 60;
            timerLabel.Text = $"{minutes:D2}:{seconds:D2}";
            if (secondsPassed == 2400)
            {
                gameTimer.Stop();
                ShowAllBombs(-1, -1);
                Form2 form2 = new Form2((Form1)form, ((Form1)form).CurrentGameMode);
                form2.ShowDialog();
                secondsPassed = 0;
            }
            CheckWin();
        }
        public static void StopTimer()
        {
            if (gameTimer != null)
            {
                gameTimer.Stop();
                gameTimer.Tick -= GameTimer_Tick;
                gameTimer = null;
            }
        }
        private static void MapInitialization()
        {
            for (int i = 0; i < mapSize; i++)
                for (int j = 0; j < mapSize; j++)
                    map[i, j] = 0;
        }

        private static void ButtonsInitialization(Form current)
        {
            int verticalOffset = 50;

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    Button button = new Button();
                    button.Location = new Point(j * cellSize, i * cellSize + verticalOffset);
                    button.Size = new Size(cellSize, cellSize);
                    button.Image = FindImage(0, 0);
                    button.MouseUp += OnButtonPressedMouse;
                    button.Tag = new Point(i, j);
                    current.Controls.Add(button);
                    buttons[i, j] = button;
                }
            }
        }

        private static void OnButtonPressedMouse(object sender, MouseEventArgs e)
        {

            Button pressedButton = sender as Button;
            Clicks++;
            ClicksLabel.Text = $"Нажатия:{Clicks:D2}";
            switch (e.Button)
            {
                case MouseButtons.Right:
                    OnRightButtonPressed(pressedButton);
                    break;
                case MouseButtons.Left:
                    OnLeftButtonPressed(pressedButton);
                    break;
            }
            CheckWin();
        }

        private static void OnRightButtonPressed(Button pressedButton)
        {
            if (FirstStep)
            {
                MessageBox.Show("Сначала откройте хотя бы одну клетку!", "Информация",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Point point = (Point)pressedButton.Tag;
            int i = point.X;
            int j = point.Y;

            if (i < 0 || j < 0 || i >= mapSize || j >= mapSize)
                return;

            if (cellStates[i, j] == CellState.Opened) return;

            if (cellStates[i, j] == CellState.Flagged)
            {
                pressedButton.Image = FindImage(0, 0);
                cellStates[i, j] = CellState.Closed;
                flagsCount--;
            }
            else if (flagsCount < bombsCount)
            {
                pressedButton.Image = FindImage(0, 2);
                cellStates[i, j] = CellState.Flagged;
                flagsCount++;
            }
            else
            {
                MessageBox.Show($"Максимум {bombsCount} флагов!", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UpdateFlagsLabel();
        }

        private static void OnLeftButtonPressed(Button pressedButton)
        {
            Point point = (Point)pressedButton.Tag;
            int i = point.X;
            int j = point.Y;

            if (cellStates[i, j] == CellState.Flagged || cellStates[i, j] == CellState.Opened)
                return;
            pressedButton.Enabled = false;

            if (FirstStep)
            {
                FirstCoord = new Point(j, i);
                SeedMap();
                countBombs();
                FirstStep = false;
                gameTimer.Start();
            }

            OpenCells(i, j);

            if (map[i, j] == -1)
            {
                ShowAllBombs(i, j);
                StopTimer();
                Form2 form2 = new Form2((Form1)form, ((Form1)form).CurrentGameMode);
                form2.ShowDialog();
                Clicks = 0;
            }
        }

        private static void UpdateFlagsLabel()
        {
            flagsLabel.Text = $"Флаги: {flagsCount}/{bombsCount}";
            flagsLabel.ForeColor = flagsCount > bombsCount ? Color.Red : Color.Black;
        }

        private static void CheckWin()
        {
            int flaggedMines = 0;
            int incorrectFlags = 0;
            int openedSafeCells = 0;
            int totalSafeCells = mapSize * mapSize - bombsCount;

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (cellStates[i, j] == CellState.Flagged)
                    {
                        if (map[i, j] == -1)
                            flaggedMines++;
                        else
                            incorrectFlags++;
                    }
                    else if (cellStates[i, j] == CellState.Opened && map[i, j] != -1)
                    {
                        openedSafeCells++;
                    }
                }
            }

            // Условие победы: либо все мины отмечены флагами правильно,
            // либо все безопасные клетки открыты
            if ((flaggedMines == bombsCount && incorrectFlags == 0) ||
                openedSafeCells == totalSafeCells)
            {
                // Останавливаем таймер
                gameTimer.Stop();

                // Получаем текущие значения
                int currentTime = secondsPassed;
                int currentClicks = Clicks;

                // Загружаем предыдущий рекорд
                LoadRecord();

                // Проверяем, является ли текущий результат рекордом
                bool isNewRecord = IsNewRecord(currentTime, currentClicks);

                // Если это новый рекорд - сохраняем
                if (isNewRecord)
                {
                    bestRecord = new GameRecord
                    {
                        Time = currentTime,
                        Clicks = currentClicks,
                        Date = DateTime.Now
                    };
                    SaveRecord(bestRecord);
                }

                // Формируем сообщение с результатами
                string message = $"Поздравляем с победой!\n\n" +
                                 $"Время: {currentTime / 60:D2}:{currentTime % 60:D2}\n" +
                                 $"Количество нажатий: {currentClicks}\n\n";

                if (bestRecord != null)
                {
                    message += $"Лучший результат:\n" +
                               $"Время: {bestRecord.Time / 60:D2}:{bestRecord.Time % 60:D2}\n" +
                               $"Нажатия: {bestRecord.Clicks}\n" +
                               $"Дата: {bestRecord.Date.ToShortDateString()}\n\n";
                }

                if (isNewRecord)
                {
                    message += "НОВЫЙ РЕКОРД!";
                }

                // Показываем сообщение
                MessageBox.Show(message, "Победа!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ((Form1)form).RestoreMenu();
                Clicks = 0;
            }
        }

        private static void ShowAllBombs(int iBomb, int jBomb)
        {
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (map[i, j] == -1)
                    {
                        if (i == iBomb && j == jBomb)
                            buttons[i, j].Image = FindImage(1, 2);
                        else if (buttons[i, j].Image != FindImage(0, 2))
                            buttons[i, j].Image = FindImage(3, 2);
                    }
                    else if (buttons[i, j].Image == FindImage(0, 2))
                    {
                        buttons[i, j].Image = FindImage(2, 2);
                    }
                }
            }
        }

        public static Image FindImage(int xPos, int yPos)
        {
            Image image = new Bitmap(cellSize, cellSize);
            Graphics g = Graphics.FromImage(image);
            g.DrawImage(sprite, new Rectangle(new Point(0, 0), new Size(cellSize, cellSize)), 0 + 32 * xPos, 0 + 32 * yPos, 33, 33, GraphicsUnit.Pixel);
            return image;
        }

        private static void SeedMap()
        {
            Random rnd = new Random();
            int plantedBombs = 0;

            while (plantedBombs < bombsCount)
            {
                int posI = rnd.Next(0, mapSize);
                int posJ = rnd.Next(0, mapSize);

                if (map[posI, posJ] != -1 &&
                    !(Math.Abs(posI - FirstCoord.Y) <= 1 && Math.Abs(posJ - FirstCoord.X) <= 1))
                {
                    map[posI, posJ] = -1;
                    plantedBombs++;
                }
            }
        }

        private static void countBombs()
        {
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (map[i, j] == -1)
                    {
                        for (int k = i - 1; k < i + 2; k++)
                        {
                            for (int l = j - 1; l < j + 2; l++)
                            {
                                if (!AtBorder(k, l) || map[k, l] == -1)
                                    continue;
                                map[k, l] = map[k, l] + 1;
                            }
                        }
                    }
                }
            }
        }

        private static bool AtBorder(int i, int j)
        {
            return i >= 0 && j >= 0 && i < mapSize && j < mapSize;
        }

        private static void OpenCell(int i, int j)
        {
            if (!AtBorder(i, j)) return;

            buttons[i, j].Enabled = false;
            cellStates[i, j] = CellState.Opened;

            switch (map[i, j])
            {
                case 1: buttons[i, j].Image = FindImage(1, 0); break;
                case 2: buttons[i, j].Image = FindImage(2, 0); break;
                case 3: buttons[i, j].Image = FindImage(3, 0); break;
                case 4: buttons[i, j].Image = FindImage(4, 0); break;
                case 5: buttons[i, j].Image = FindImage(0, 1); break;
                case 6: buttons[i, j].Image = FindImage(1, 1); break;
                case 7: buttons[i, j].Image = FindImage(2, 1); break;
                case 8: buttons[i, j].Image = FindImage(3, 1); break;
                case -1: buttons[i, j].Image = FindImage(1, 2); break;
                case 0: buttons[i, j].Image = FindImage(0, 0); break;
            }
        }

        private static void OpenCells(int i, int j)
        {
            if (!AtBorder(i, j)) return;

            OpenCell(i, j);

            if (map[i, j] > 0)
                return;

            for (int k = i - 1; k < i + 2; k++)
            {
                for (int l = j - 1; l < j + 2; l++)
                {
                    if (!AtBorder(k, l)) continue;
                    if (!buttons[k, l].Enabled) continue;
                    if (map[k, l] == 0)
                        OpenCells(k, l);
                    else if (map[k, l] > 0)
                        OpenCell(k, l);
                }
            }
        }
        [Serializable]
        public class GameRecord
        {
            public int Time { get; set; }
            public int Clicks { get; set; }
            public DateTime Date { get; set; }
        }
        private static GameRecord bestRecord;
        private const string RecordsFileName = "Bigminesweeper_records.dat";

        // Загрузка рекорда из файла
        private static void LoadRecord()
        {
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), RecordsFileName);

            if (File.Exists(filePath))
            {
                try
                {
                    using (FileStream fs = new FileStream(filePath, FileMode.Open))
                    {
                        BinaryFormatter formatter = new BinaryFormatter();
                        bestRecord = (GameRecord)formatter.Deserialize(fs);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке рекорда: {ex.Message}");
                    bestRecord = null;
                }
            }
        }

        // Сохранение рекорда в файл
        private static void SaveRecord(GameRecord record)
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string filePath = Path.Combine(appDataPath, RecordsFileName);

            try
            {
                // Создаем папку AppData, если ее нет
                Directory.CreateDirectory(appDataPath);

                using (FileStream fs = new FileStream(filePath, FileMode.Create))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(fs, record);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении рекорда: {ex.Message}");
            }
        }

        private static bool IsNewRecord(int time, int clicks)
        {
            if (bestRecord == null) return true;

            if (time < bestRecord.Time) return true;
            if (time == bestRecord.Time && clicks < bestRecord.Clicks) return true;

            return false;
        }
    }
}
