using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace Ejercicio3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }
        private void Boton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "Evento Click recibido por el botón.");
            // No marcamos e.Handled = true: el evento sigue hacia el padre.
        }

        private void Panel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "Button.Click es un evento bubbling: se propaga desde el botón hacia sus contenedores, como este StackPanel.");
        }
    }
}
