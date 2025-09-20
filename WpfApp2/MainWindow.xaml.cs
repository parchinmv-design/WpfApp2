using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab2Assignment1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Color_Click(object sender, RoutedEventArgs e)
        {
            var element = (FrameworkElement)sender;
            string tag = element.Tag.ToString();

            switch (tag)
            {
                case "red":
                    Background = Brushes.Red;
                    statusText.Text = "Установлен красный фон";
                    break;
                case "green":
                    Background = Brushes.Green;
                    statusText.Text = "Установлен зеленый фон";
                    break;
                case "blue":
                    Background = Brushes.Blue;
                    statusText.Text = "Установлен синий фон";
                    break;
                case "reset":
                    Background = Brushes.White;
                    statusText.Text = "Фон сброшен к стандартному";
                    break;
            }
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Разработчик: Михаил\nВерсия: 1.0", "О разработчике");
            statusText.Text = "Открыта информация о разработчике";
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // Обработчики для отображения подсказок в статусной строке
        private void MenuItem_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var item = (MenuItem)sender;
            statusText.Text = item.Header.ToString().Replace("_", "");
        }

        private void Button_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            var button = (Button)sender;
            statusText.Text = button.ToolTip.ToString();
        }

        private void UIElement_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            statusText.Text = "Готово";
        }
    }
}