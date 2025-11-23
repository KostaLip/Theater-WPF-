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
    /// Interaction logic for FrmRepertoar.xaml
    /// </summary>
    public partial class FrmRepertoar : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();

        public bool azuriraj;
        public DataRowView red;

        public FrmRepertoar()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtBrojRepertoara.Focus();
        }

        public FrmRepertoar(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtBrojRepertoara.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            string vratiKorisnika = @"select korisnikID, prezimeKor from tblKorisnik";
            DataTable dtKorisnik = new DataTable();
            SqlDataAdapter daKorisnik = new SqlDataAdapter(vratiKorisnika, konekcija);
            daKorisnik.Fill(dtKorisnik);
            cbVlasnikRepertoara.ItemsSource = dtKorisnik.DefaultView;
            daKorisnik.Dispose();
            dtKorisnik.Dispose();
        }

        private void btnOtkaziRepertoar_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajRepertoar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                DateTime date = (DateTime)dpDatumRepertoara.SelectedDate;
                string datum = date.ToString("yyyy-MM-dd");
                cmd.Parameters.Add("@brojRepertoara", SqlDbType.Int).Value = txtBrojRepertoara.Text;
                cmd.Parameters.Add("@datumVazenja", SqlDbType.DateTime).Value = datum;
                cmd.Parameters.Add("@korisnikID", SqlDbType.Int).Value = cbVlasnikRepertoara.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblRepertoar set vrijemeRep = @datumVazenja, brPredstava = @brojRepertoara, 
                                        korisnikID = @korisnikID where repertoarID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblRepertoar (vrijemeRep, brPredstava, korisnikID) 
                                  values (@datumVazenja, @brojRepertoara, @korisnikID)";
                }
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                this.Close();
            }
            catch (SqlException)
            {
                MessageBox.Show("Unsos podataka nije validan", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Unsos podataka nije validan", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }
    }
}
