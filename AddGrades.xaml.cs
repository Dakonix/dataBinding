using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DataBindingZadanie
{
    public partial class AddGrades : Window
    {
        private Uczen u1;
        public AddGrades(Uczen u)
        {
            u1 = u;
            InitializeComponent();
            PrzygotujWiazanie();
        }
        private void PrzygotujWiazanie()
        {
            grid.DataContext = u1;
        }
        private void bGrade_Click(object sender, RoutedEventArgs e)
        {
            Button but = (Button)sender;
            u1.ListaOcen.Add(Convert.ToInt32(but.Content));
            Close();
        }
    }
}
