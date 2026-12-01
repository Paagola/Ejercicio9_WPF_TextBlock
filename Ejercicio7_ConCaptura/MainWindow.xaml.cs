using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Ejercicio7_ConCaptura
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }
        private void Provocar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int[] numeros = new int[3];
                numeros[5] = 10;
            }
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show(this, "Excepción capturada: " + ex.Message, "Error controlado", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
