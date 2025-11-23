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
    /// Interaction logic for FrmGledalac.xaml
    /// </summary>
    public partial class FrmGledalac : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();
        public bool azuriraj;
        public DataRowView red;
        public FrmGledalac()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImeGled.Focus();
        }

        public FrmGledalac(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImeGled.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void btnOtkaziGled_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajGled_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@imeGled", SqlDbType.NVarChar).Value = txtImeGled.Text;
                cmd.Parameters.Add("@prezimeGled", SqlDbType.NVarChar).Value = txtPrezimeGled.Text;
                cmd.Parameters.Add("@adresaGled", SqlDbType.NVarChar).Value = txtAdresaGled.Text;
                cmd.Parameters.Add("@gradGled", SqlDbType.NVarChar).Value = txtGradGled.Text;
                cmd.Parameters.Add("@kontaktGled", SqlDbType.NVarChar).Value = txtKontaktGled.Text;
                cmd.Parameters.Add("@jmbgGled", SqlDbType.NVarChar).Value = txtJmbgGled.Text;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblGledalac set imeGled = @imeGled, prezimeGled = @prezimeGled, 
                                       gdresaGled = @adresaGled, gradGled = @gradGled, kontaktGled = @kontaktGled, jmbgGled = @jmbgGled where gledalacID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblGledalac(imeGled, prezimeGled, gdresaGled, gradGled, kontaktGled, jmbgGled) 
                                    values (@imeGled, @prezimeGled, @adresaGled, @gradGled, @kontaktGled, @jmbgGled)";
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
