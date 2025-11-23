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
    /// Interaction logic for FrmKarta.xaml
    /// </summary>
    public partial class FrmKarta : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();

        public bool azuriraj;
        public DataRowView red;

        public FrmKarta()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtBrojKarte.Focus();
        }

        public FrmKarta(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtBrojKarte.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            try
            {
                string vratiPredstavu = @"select predstavaID, brSale from tblPredstava";
                DataTable dtPredstava = new DataTable();
                SqlDataAdapter daPredstava = new SqlDataAdapter(vratiPredstavu, konekcija);
                daPredstava.Fill(dtPredstava);
                cbPredstavaKarte.ItemsSource = dtPredstava.DefaultView;
                daPredstava.Dispose();
                dtPredstava.Dispose();
            }
            catch (SqlException)
            {
                MessageBox.Show("Neuspjesno ucitani podaci", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnOtkaziKartu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajKartu_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@brojKarte", SqlDbType.NVarChar).Value = txtBrojKarte.Text;
                cmd.Parameters.Add("@brojSjedista", SqlDbType.NVarChar).Value = txtBrojSjedista.Text;
                cmd.Parameters.Add("@cijena", SqlDbType.Float).Value = txtCijenaKarte.Text;
                cmd.Parameters.Add("@popust", SqlDbType.Float).Value = txtPopust.Text;
                cmd.Parameters.Add("@predstavaID", SqlDbType.Int).Value = cbPredstavaKarte.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblKarta set brKarte = @brojKarte, brSjedista = @brojSjedista, cijenaKarte = @cijena, 
                                        iznosPopusta = @popust, predstavaID = @predstavaID where kartaID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblKarta (brKarte, brSjedista, cijenaKarte, iznosPopusta, predstavaID) 
                                    values (@brojKarte, @brojSjedista, @cijena, @popust, @predstavaID)";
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
                if(konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }
    }
}
