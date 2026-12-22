using Avalonia.Controls;
using Avalonia.Interactivity;

namespace StudyPractice_C7124K_Var17;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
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

        string result = $"Статистика команды: {team}\n";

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
}