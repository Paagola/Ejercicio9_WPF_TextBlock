using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Ejercicio9
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }
        private void Contacto_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "Gracias por contactar. ¡Estaremos encantados de ayudarte!", "Información de contacto");
        }
    }
}
