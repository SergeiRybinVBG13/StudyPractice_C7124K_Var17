using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System.IO;

namespace StudyPractice_C7124K_Var17;

public partial class MainWindow : Window
{
    private string resultColor = "Синий";
    private double resultFontSize = 16;

    private void LoadSettings()
    {
        if (!File.Exists("settings.txt"))
            return;

        string[] settings = File.ReadAllLines("settings.txt");

        if (settings.Length < 2)
            return;

        resultColor = settings[0];

        if (double.TryParse(settings[1],
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out double size))
        {
            if (size >= 10 && size <= 30)
                resultFontSize = size;
        }

        ApplySettings();
    }

    private void ApplySettings()
    {
        ResultText.FontSize = resultFontSize;

        ResultText.Foreground = resultColor switch
        {
            "Чёрный" => Brushes.Black,
            "Красный" => Brushes.Red,
            "Зелёный" => Brushes.Green,
            _ => Brushes.Blue
        };
    }


    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
    }

    // Очистка всех полей
    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        InputTeam.Text = "";
        InputScored.Text = "";
        InputConceded.Text = "";

        RadioDifference.IsChecked = true;
        CheckAverage.IsChecked = false;

        ResultText.Text = "Результат отобразится здесь";
    }

    // Выход из приложения
    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    // О программе
    private async void About_Click(object? sender, RoutedEventArgs e)
    {
        var aboutWindow = new AboutWindow();
        await aboutWindow.ShowDialog(this);
    }


    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        // Получаем название команды
        string team = InputTeam.Text ?? "";

        if (string.IsNullOrWhiteSpace(team))
        {
            ResultText.Text = "Введите название команды.";
            return;
        }

        if (!int.TryParse(InputScored.Text, out int scored) || scored < 0)
        {
            ResultText.Text = "Введите корректное количество забитых голов.";
            return;
        }

        if (!int.TryParse(InputConceded.Text, out int conceded) || conceded < 0)
        {
            ResultText.Text = "Введите корректное количество пропущенных голов.";
            return;
        }

        string result = $"Статистика команды {team}\n";

        if (RadioDifference.IsChecked == true)
        {
            int difference = scored - conceded;
            result += $"Разница голов: {difference}";
        }
        // Соотношение голов
        else if (RadioRatio.IsChecked == true)
        {
            if (conceded == 0)
                result += "Нельзя вычислить соотношение: пропущено 0 голов.";
            else
                result += $"Соотношение голов: {(double)scored / conceded:F2}";
        }
        // Стиль игры
        else if (RadioStyle.IsChecked == true)
        {
            if (scored > conceded)
                result += "Стиль игры: атакующий";
            else if (scored == conceded)
                result += "Стиль игры: сбалансированный";
            else
                result += "Стиль игры: оборонительный";
        }
        else
        {
            ResultText.Text = "Выберите тип расчёта!";
            return;
        }

        if (CheckAverage.IsChecked == true)
        {
            double average = scored / 10.0;
            result += $"\nСредняя результативность за 10 матчей: {average:F2}";
        }

        ResultText.Text = result;
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        var settingsWindow = new SettingsWindow();
        await settingsWindow.ShowDialog(this);
        LoadSettings();
    }
}