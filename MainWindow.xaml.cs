using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace DataBindingZadanie
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Uczen> ListaUczniow = new ObservableCollection<Uczen>();
        public ObservableCollection<string> ListaKlas = new ObservableCollection<string>();
        public ObservableCollection<string> ListaKlasW = new ObservableCollection<string>();
        public MainWindow()
        {
            InitializeComponent();
            WypelnijKlasami();
            PrzygotujWiazanie();
            LoadFromFile();
            CollectionViewSource.GetDefaultView(lstProdukty.ItemsSource).Refresh();
        }
        private void PrzygotujWiazanie()
        {
            cb.ItemsSource = ListaKlasW;
            kolKlasa.ItemsSource = ListaKlas;
            lstProdukty.ItemsSource = ListaUczniow;
            CollectionView widok = (CollectionView)CollectionViewSource.GetDefaultView(lstProdukty.ItemsSource);
            widok.Filter = FiltrUzytkownika;
            widok.GroupDescriptions.Add(new PropertyGroupDescription("Klasa"));
            widok.SortDescriptions.Add(new SortDescription("Klasa", ListSortDirection.Ascending));
        }
        private void LoadFromFile()
        {
            try
            {
                string data = File.ReadAllText("../../szkola.txt");
                string realData = "";
                for (int i = 0; i < data.Length; i++)
                {
                    if (data[i] != '\n') realData += data[i];
                }
                if (realData[realData.Length - 1] == ';')
                {
                    realData = realData.Remove(realData.LastIndexOf(';'));
                }
                data = realData;
                string[] studentsArr = data.Split(';');
                foreach (string el in studentsArr)
                {
                    string[] elementsArr = el.Split(',');
                    string[] gradesArr = elementsArr[7].Split('/');
                    List<int> grades = new List<int>();
                    if (gradesArr.Length > 0)
                    {
                        foreach (string grade in gradesArr)
                        {
                            if(!String.IsNullOrEmpty(grade)) grades.Add(Convert.ToInt32(grade));
                        }
                    }
                    ListaUczniow.Add(new Uczen(elementsArr[0], elementsArr[1], elementsArr[2], Convert.ToInt64(elementsArr[3]), elementsArr[4], Convert.ToInt32(elementsArr[5]), elementsArr[6], grades));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void WypelnijKlasami()
        {
            for(int i = 1; i < 6; i++)
            {
                for(char j = 'A'; j < 'L'; j++)
                {
                    ListaKlas.Add(i.ToString() + j);
                }
            }
            foreach (string el in ListaKlas) ListaKlasW.Add(el);
            ListaKlasW.Add("Wszystkie");
        }

        private bool FiltrUzytkownika(object item)
        {
            int count = 0;
            switch(cbFilter.SelectedIndex)
            {
                case 0:
                    {
                        if (String.IsNullOrEmpty(txtFilter.Text)) count++;
                        else if ((item as Uczen).Klasa.IndexOf(txtFilter.Text) >= 0) count++;
                        break;
                    }
                case 1:
                    {
                        if (String.IsNullOrEmpty(txtFilter.Text)) count++;
                        else if ((item as Uczen).Imie.IndexOf(txtFilter.Text) >= 0) count++;
                        break;
                    }
                case 2:
                    {
                        if (String.IsNullOrEmpty(txtFilter.Text)) count++;
                        else if ((item as Uczen).Nazwisko.IndexOf(txtFilter.Text) >= 0) count++;
                        break;
                    }
                case 3:
                    {
                        if (String.IsNullOrEmpty(txtFilter.Text)) count++;
                        else if ((item as Uczen).Pesel.ToString().IndexOf(txtFilter.Text) >= 0) count++;
                        break;
                    }
                case 4:
                    {
                        if (String.IsNullOrEmpty(txtFilter.Text)) count++;
                        else if ((item as Uczen).AdresZ.IndexOf(txtFilter.Text) >= 0) count++;
                        break;
                    }
                case 5:
                    {
                        if (String.IsNullOrEmpty(txtFilter.Text)) count++;
                        else if ((item as Uczen).nrT.ToString().IndexOf(txtFilter.Text) >= 0) count++;
                        break;
                    }
                case 6:
                    {
                        if (String.IsNullOrEmpty(txtFilter.Text)) count++;
                        else if ((item as Uczen).AdresM.IndexOf(txtFilter.Text) >= 0) count++;
                        break;
                    }
                default:
                    {
                        count++;
                        break;
                    }
            }

            if (cb.SelectedValue == null) count++;
            else if ((item as Uczen).Klasa == cb.SelectedValue.ToString()) count++;
            else if (cb.SelectedValue.ToString() == "Wszystkie") count++;

            return count == 2;
        }
        private void refreshView(object sender, TextChangedEventArgs e)
        {
            CollectionViewSource.GetDefaultView(lstProdukty.ItemsSource).Refresh();
        }
        private void refreshViewCB(object sender, SelectionChangedEventArgs e)
        {
            CollectionViewSource.GetDefaultView(lstProdukty.ItemsSource).Refresh();
        }
        private void butDel_Click(object sender, RoutedEventArgs e)
        {
            Uczen pDel = null;
            if (lstProdukty.SelectedIndex >= 0)
            {
                foreach (Uczen el in ListaUczniow)
                {
                    if (el == ((Uczen)lstProdukty.SelectedItem))
                    {
                        pDel = el;
                    }
                }
                if (pDel != null) ListaUczniow.Remove(pDel);
            }
        }
        private void butAdd_Click(object sender, RoutedEventArgs e)
        {
            Add w = new Add(this);
            w.ShowDialog();
        }
        private void butSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string data = "";
                foreach (Uczen el in ListaUczniow)
                {
                    data += String.Format("{0},{1},{2},{3},{4},{5},{6},", el.Klasa, el.Imie, el.Nazwisko, el.Pesel, el.AdresZ, el.nrT, el.AdresM);
                    if(el.ListaOcen.Count > 0)
                    {
                        foreach (int el2 in el.ListaOcen)
                        {
                            data += String.Format("{0}/", el2.ToString());
                        }
                    }
                    data += ";\n";
                }
                File.WriteAllText("../../szkola.txt", data);
                MessageBox.Show("Zapisywanie powiodło się!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void butGrades_Click(object sender, RoutedEventArgs e)
        {
            if(lstProdukty.SelectedIndex >= 0)
            {
                ShowGrades sg = new ShowGrades((Uczen)lstProdukty.SelectedItem);
                sg.ShowDialog();
            }
        }

        private void butReset_Click(object sender, RoutedEventArgs e)
        {
            CollectionView widok = (CollectionView)CollectionViewSource.GetDefaultView(lstProdukty.ItemsSource);
            widok.SortDescriptions.Clear();
            widok.SortDescriptions.Add(new SortDescription("Klasa", ListSortDirection.Ascending));
        }
    }
}
