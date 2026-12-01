using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Ejercicio2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Construimos toda la interfaz desde C#.
            Grid grid = new Grid();
            Button boton = new Button
            {
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(12)
            };
            WrapPanel panel = new WrapPanel();
            panel.Children.Add(new TextBlock { Text = "Verde", Foreground = Brushes.Green, Margin = new Thickness(0, 0, 8, 0) });
            panel.Children.Add(new TextBlock { Text = "Azul", Foreground = Brushes.Blue, Margin = new Thickness(0, 0, 8, 0) });
            panel.Children.Add(new TextBlock { Text = "Sin formato" });
            boton.Content = panel;
            grid.Children.Add(boton);
            Content = grid;
        }

    }
}
