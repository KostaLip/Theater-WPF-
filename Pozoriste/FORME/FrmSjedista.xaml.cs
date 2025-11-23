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
    /// Interaction logic for FrmSjedista.xaml
    /// </summary>
    public partial class FrmSjedista : Window

    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();

        public bool azuriraj;
        public DataRowView red;

        public FrmSjedista()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtBrojSjedista.Focus();
        }

        public FrmSjedista(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            PopuniPadajuceListe();
            txtBrojSjedista.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void PopuniPadajuceListe()
        {
            string vratiPredstavu = @"select predstavaID, brSale from tblPredstava";
            DataTable dtPredstava = new DataTable();
            SqlDataAdapter daPredstava = new SqlDataAdapter(vratiPredstavu, konekcija);
            daPredstava.Fill(dtPredstava);
            cbSjedistaPredstave.ItemsSource = dtPredstava.DefaultView;
            daPredstava.Dispose();
            dtPredstava.Dispose();
        }

        private void btnOtkaziSjediste_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajSjediste_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@brSjedista", SqlDbType.Int).Value = txtBrojSjedista.Text;
                cmd.Parameters.Add("@tipSjedista", SqlDbType.NVarChar).Value = txtTipSjedista.Text;
                cmd.Parameters.Add("@zauzeto", SqlDbType.Bit).Value = cbxZauzeto.IsChecked;
                cmd.Parameters.Add("@predstavaID", SqlDbType.NVarChar).Value = cbSjedistaPredstave.SelectedValue;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblSjedista set brSjedista = @brSjedista, tipSjedista = @tipSjedista, 
                                        zauzeto = @zauzeto, predstavaID = @predstavaID where sjedistaID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblSjedista (brSjedista, tipSjedista, zauzeto, predstavaID) 
                                values (@brSjedista, @tipSjedista, @zauzeto, @predstavaID)";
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
