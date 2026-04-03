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
    public partial class ShowGrades : Window
    {
        private Uczen student;
        public ShowGrades(Uczen s)
        {
            student = s;
            InitializeComponent();
            PrzygotujWiazanie();
            Average();
        }
        private void PrzygotujWiazanie()
        {
            grid.DataContext = student;
            list.ItemsSource = student.ListaOcen;
        }
        private void Average()
        {
            float sum = 0;
            foreach (int el in student.ListaOcen)
            {
                sum += el;
            }
            srednia.Content = String.Format("Średnia ocen: {0}", sum / student.ListaOcen.Count);
        }
        private void butReturn_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void butDel_Click(object sender, RoutedEventArgs e)
        {
            if (list.SelectedIndex >= 0)
            {
                student.ListaOcen.RemoveAt(list.SelectedIndex);
                CollectionViewSource.GetDefaultView(list.ItemsSource).Refresh();
                Average();
            }
        }

        private void butAdd_Click(object sender, RoutedEventArgs e)
        {
            AddGrades add = new AddGrades(student);
            add.ShowDialog();
            CollectionViewSource.GetDefaultView(list.ItemsSource).Refresh();
            Average();
        }
    }
}
