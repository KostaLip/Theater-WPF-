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
    /// Interaction logic for FrmKorisnik.xaml
    /// </summary>
    public partial class FrmKorisnik : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();
        public bool azuriraj;
        public DataRowView red;
        public FrmKorisnik()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImeKor.Focus();
        }

        public FrmKorisnik(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImeKor.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void txtOtkaziKor_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtSacuvajKor_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@imeKor", SqlDbType.NVarChar).Value = txtImeKor.Text;
                cmd.Parameters.Add("@prezimeKor", SqlDbType.NVarChar).Value = txtPrezimeKor.Text;
                cmd.Parameters.Add("@adresaKor", SqlDbType.NVarChar).Value = txtAdresaKor.Text;
                cmd.Parameters.Add("@gradKor", SqlDbType.NVarChar).Value = txtGradKor.Text;
                cmd.Parameters.Add("@kontaktKor", SqlDbType.NVarChar).Value = txtKontaktKor.Text;
                cmd.Parameters.Add("@jmbgKor", SqlDbType.NVarChar).Value = txtJmbgKor.Text;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblKorisnik set imeKor = @imeKor, prezimeKor = @prezimeKor, adresaKor = @adresaKor, 
                                    gradKor = @gradKor, kontaktKor = @kontaktKor, jmbgKor = @jmbgKor where korisnikID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblKorisnik (imeKor, prezimeKor, adresaKor, gradKor, kontaktKor, jmbgKor) 
                                  values (@imeKor, @prezimeKor, @adresaKor, @gradKor, @kontaktKor, @jmbgKor)";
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
