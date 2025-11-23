using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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

namespace Pozoriste.FORME
{
    /// <summary>
    /// Interaction logic for Registracija.xaml
    /// </summary>
    public partial class Registracija : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();

        public Registracija()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnDodaj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@ime", SqlDbType.NVarChar).Value = txtIme.Text;
                cmd.Parameters.Add("@prezime", SqlDbType.NVarChar).Value = txtPrezime.Text;
                cmd.Parameters.Add("@adresa", SqlDbType.NVarChar).Value = txtAdresa.Text;
                cmd.Parameters.Add("@grad", SqlDbType.NVarChar).Value = txtGrad.Text;
                cmd.Parameters.Add("@kontakt", SqlDbType.NVarChar).Value = txtKontakt.Text;
                cmd.Parameters.Add("@jmbg", SqlDbType.NVarChar).Value = txtJmbg.Text;
                cmd.CommandText = @"insert into tblKorisnik(imeKor, prezimeKor, adresaKor, gradKor, kontaktKor, jmbgKor)
                                    values (@ime, @prezime, @adresa, @grad, @kontakt, @jmbg)";
                if(txtIme.Text == "" || txtJmbg.Text == "")
                {
                    MessageBox.Show("Morate unijeti IME i JMBG", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                else if(txtJmbg.Text.Length != 13)
                {
                    MessageBox.Show("JMBG mora imati 13 brojeva", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                this.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unsos podataka nije validan", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if(konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }
    }
}
