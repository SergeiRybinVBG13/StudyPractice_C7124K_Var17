using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.IO;

namespace StudyPractice_C7124K_Var17;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        string color = (ColorComboBox.SelectedItem as ComboBoxItem)?
            .Content?.ToString() ?? "Синий";

        decimal fontSize = FontSizeInput.Value ?? 16;

        string settings = $"{color}\n{fontSize.ToString(
            System.Globalization.CultureInfo.InvariantCulture)}";

        File.WriteAllText("settings.txt", settings);

        Close();
    }

}
