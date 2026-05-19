using System;
using System.Windows
;
using System.Windows.Media
;
namespace RandomNumberGame
{
    public partial class MainWindow : Window
    {
        private int random_number;
        private int count_p;
        public MainWindow()
        {
            InitializeComponent();
            Start();
        }
        public void Start()
        {
            Random r = new Random();
            random_number = r.Next(1, 101);
            count_p = 0;
            Display.Foreground = Brushes.Black
;
            Display.Text = "Угадай число";
            Input_Number.Text = "";
        }
        private void Check()
        {
            string text = Input_Number.Text.Trim();
            if (!int.TryParse(text, out int number))
            {
                Display.Foreground = Brushes.DarkRed;
                Display.Text = "Ошибка введите число";
                return;
            }
            if (number < 1 || number > 100)
            {
                Display.Foreground = Brushes.DarkRed;
                Display.Text = "Ошибка введите число от 1 до 100";
                return;
            }
            count_p++;
            if (number > random_number)
            {
                Display.Foreground = Brushes.Green
;
                Display.Text = $"Меньше (попытка {count_p})";
            }
            else if (number < random_number)
            {
                Display.Foreground = Brushes.Red
;
                Display.Text = $"Больше (попытка {count_p})";
            }
            else
            {
                Display.Foreground = Brushes.Black
;
                Display.Text = $"Победа Загаданное число: {random_number} Число попыток: {count_p}";
            }
        }
        private void Check_button_Click(object sender, RoutedEventArgs e)
        {
            Check();
        }
        private void New_Game_Button_Click(object sender, RoutedEventArgs e)
        {
            Start();
        }
    }
}