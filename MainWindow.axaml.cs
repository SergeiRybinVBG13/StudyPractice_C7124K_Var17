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
        ResultText.Text = "Кнопка работает!";
    }
}