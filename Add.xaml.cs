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
    public partial class Add : Window
    {
        private MainWindow win;
        public List<int> gradesToAdd = new List<int>();
        public Add(MainWindow w)
        {
            InitializeComponent();
            win = w;
            tb1.ItemsSource = win.ListaKlas;
        }

        private void but1_Click(object sender, RoutedEventArgs e)
        {
            if (tb1.SelectedValue != null && !String.IsNullOrEmpty(tb2.Text) && !String.IsNullOrEmpty(tb3.Text) && !String.IsNullOrEmpty(tb4.Text) && !String.IsNullOrEmpty(tb5.Text) &&
                !String.IsNullOrEmpty(tb6.Text) && !String.IsNullOrEmpty(tb7.Text) && tb2.Text.IndexOf(";") < 0 && tb2.Text.IndexOf(",") < 0 && tb3.Text.IndexOf(";") < 0 &&
                tb3.Text.IndexOf(",") < 0 && tb4.Text.IndexOf(";") < 0 && tb4.Text.IndexOf(",") < 0 && tb5.Text.IndexOf(";") < 0 && tb5.Text.IndexOf(",") < 0 && tb6.Text.IndexOf(";") < 0 &&
                tb6.Text.IndexOf(",") < 0 && tb7.Text.IndexOf(";") < 0 && tb7.Text.IndexOf(",") < 0 && tb7.Text.IndexOf("@") >= 0)
            {
                try
                {
                    win.ListaUczniow.Add(new Uczen(tb1.SelectedValue.ToString(), tb2.Text, tb3.Text, Convert.ToInt64(tb4.Text), tb5.Text, Convert.ToInt32(tb6.Text), tb7.Text, gradesToAdd));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    win.ListaUczniow.Add(new Uczen(tb1.SelectedValue.ToString(), tb2.Text, tb3.Text, 0, tb5.Text, 0, tb7.Text, gradesToAdd));
                }
                Close();
            }
        }

        private void bGrade_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            gradesToAdd.Add(Convert.ToInt32(btn.Content));
            tb8.Text += btn.Content + " ";
        }

        private void bDel_Click(object sender, RoutedEventArgs e)
        {
            if(gradesToAdd.Count > 0)
            {
                gradesToAdd.RemoveAt(gradesToAdd.Count - 1);
                tb8.Text = tb8.Text.Substring(0, tb8.Text.Length - 2);
            }
        }
    }
}
