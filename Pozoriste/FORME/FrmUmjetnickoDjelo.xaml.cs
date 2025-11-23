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
    /// Interaction logic for FrmUmjetnickoDjelo.xaml
    /// </summary>
    public partial class FrmUmjetnickoDjelo : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();

        public bool azuriraj;
        public DataRowView red;

        public FrmUmjetnickoDjelo()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtNazivDjela.Focus();
        }

        public FrmUmjetnickoDjelo(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtNazivDjela.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            string vratiPisca = @"select pisacID, prezimePisca from tblPisac";
            DataTable dtPisac = new DataTable();
            SqlDataAdapter daPisac= new SqlDataAdapter(vratiPisca, konekcija);
            daPisac.Fill(dtPisac);
            cbPisacDjela.ItemsSource = dtPisac.DefaultView;
            daPisac.Dispose();
            dtPisac.Dispose();
        }

        private void btnOtkaziDjleo_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajDjelo_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                DateTime date = (DateTime)dpGodinaNastankaDjela.SelectedDate;
                string datum = date.ToString("yyyy-MM-dd");
                cmd.Parameters.Add("@nazivDjela", SqlDbType.NVarChar).Value = txtNazivDjela.Text;
                cmd.Parameters.Add("@zanr", SqlDbType.NVarChar).Value = txtZanrDjela.Text;
                cmd.Parameters.Add("@datumNastanka", SqlDbType.DateTime).Value = datum;
                cmd.Parameters.Add("@pisacID", SqlDbType.Int).Value = cbPisacDjela.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblUmjetnickoDjelo set nazivDjela = @nazivDjela, zanr = @zanr, godinaNastanka = @datumNastanka, 
                                    pisacID = @pisacID where umjetnickoDjeloID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblUmjetnickoDjelo (nazivDjela, zanr, godinaNastanka, pisacID) 
                                  values (@nazivDjela, @zanr, @datumNastanka, @pisacID)";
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
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }
    }
}
