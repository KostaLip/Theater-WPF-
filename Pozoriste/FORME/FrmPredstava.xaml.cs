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
    /// Interaction logic for FrmPredstava.xaml
    /// </summary>
    public partial class FrmPredstava : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();

        public bool azuriraj;
        public DataRowView red;

        public FrmPredstava()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe1();
            PopuniPadajuceListe2();
            txtBrojPredstave.Focus();
        }

        public FrmPredstava(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe1();
            PopuniPadajuceListe2();
            txtBrojPredstave.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe1()
        {
            string vratiDjelo = @"select umjetnickoDjeloID, nazivDjela from tblUmjetnickoDjelo";
            DataTable dtUmjetnickoDjelo = new DataTable();
            SqlDataAdapter daUmjetnickoDjelo = new SqlDataAdapter(vratiDjelo, konekcija);
            daUmjetnickoDjelo.Fill(dtUmjetnickoDjelo);
            cbPozorisniKomad.ItemsSource = dtUmjetnickoDjelo.DefaultView;
            daUmjetnickoDjelo.Dispose();
            dtUmjetnickoDjelo.Dispose();
        }

        private void PopuniPadajuceListe2()
        {
            string vratiRepertoar = @"select repertoarID, brPredstava from tblRepertoar";
            DataTable dtRepertoar = new DataTable();
            SqlDataAdapter daRepertoar = new SqlDataAdapter(vratiRepertoar, konekcija);
            daRepertoar.Fill(dtRepertoar);
            cbBrRepertoaraPredstave.ItemsSource = dtRepertoar.DefaultView;
            daRepertoar.Dispose();
            dtRepertoar.Dispose();
        }

        private void btnOtkaziPredstavu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajPredstavu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                DateTime date = (DateTime)dpDatumPredstave.SelectedDate;
                string datum = date.ToString("yyyy-MM-dd");
                cmd.Parameters.Add("@brSale", SqlDbType.NVarChar).Value = txtBrojPredstave.Text;
                cmd.Parameters.Add("@datumIzvodjenja", SqlDbType.DateTime).Value = datum;
                cmd.Parameters.Add("@pozorisniKomad", SqlDbType.Int).Value = cbPozorisniKomad.SelectedValue;
                cmd.Parameters.Add("@brRepertoara", SqlDbType.Int).Value = cbBrRepertoaraPredstave.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblPredstava set brSale = @brSale, vrijemePocetka = @datumIzvodjenja, 
                                    umjetnickoDjeloID = @pozorisniKomad, repertoarID = @brRepertoara where predstavaID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblPredstava (brSale, vrijemePocetka, umjetnickoDjeloID, repertoarID) 
                                  values (@brSale, @datumIzvodjenja, @pozorisniKomad, @brRepertoara)";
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
