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
    /// Interaction logic for FrmGlumac.xaml
    /// </summary>
    public partial class FrmGlumac : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();

        public bool azuriraj;
        public DataRowView red;

        public FrmGlumac()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtImeGlum.Focus();
        }

        public FrmGlumac(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtImeGlum.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            string vratiPredstavu = @"select predstavaID, brSale from tblPredstava";
            DataTable dtPredstava = new DataTable();
            SqlDataAdapter daPredstava = new SqlDataAdapter(vratiPredstavu, konekcija);
            daPredstava.Fill(dtPredstava);
            cbPredstavaGlum.ItemsSource = dtPredstava.DefaultView;
            daPredstava.Dispose();
            dtPredstava.Dispose();
        }

        private void btnOtkaziGlum_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajGlum_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@imeGlum", SqlDbType.NVarChar).Value = txtImeGlum.Text;
                cmd.Parameters.Add("@prezimeGlum", SqlDbType.NVarChar).Value = txtPrezimeGlum.Text;
                cmd.Parameters.Add("@adresaGlum", SqlDbType.NVarChar).Value = txtAdresaGlum.Text;
                cmd.Parameters.Add("@gradGlum", SqlDbType.NVarChar).Value = txtGradGlum.Text;
                cmd.Parameters.Add("@kontaktGlum", SqlDbType.NVarChar).Value = txtKontaktGlum.Text;
                cmd.Parameters.Add("@predstavaID", SqlDbType.Int).Value = cbPredstavaGlum.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblGlumac set imeGlum = @imeGlum, prezimeGlum = @prezimeGlum, adresaGlum = @adresaGlum, 
                                    gradGlum = @gradGlum, kontaktGlum = @kontaktGlum, predstavaID = @predstavaID where glumacID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblGlumac (imeGlum, prezimeGlum, adresaGlum, gradGlum, kontaktGlum, predstavaID) 
                                   values (@imeGlum, @prezimeGlum, @adresaGlum, @gradGlum, @kontaktGlum, @predstavaID)";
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
