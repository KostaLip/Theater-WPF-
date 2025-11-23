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
    /// Interaction logic for FrmPisac.xaml
    /// </summary>
    public partial class FrmPisac : Window
    {
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();
        public bool azuriraj;
        public DataRowView red;
        public FrmPisac()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImePisac.Focus();
        }

        public FrmPisac(bool azuriraj, DataRowView red)
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            txtImePisac.Focus();
            this.azuriraj = azuriraj;
            this.red = red;
        }

        private void btnOtkaziPisac_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnSacuvajPisac_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                konekcija.Open();
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@imePisca", SqlDbType.NVarChar).Value = txtImePisac.Text;
                cmd.Parameters.Add("@prezimePisca", SqlDbType.NVarChar).Value = txtPrezimePisac.Text;
                if (azuriraj)
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                    cmd.CommandText = @"update tblPisac set imePisca = @imePisca, prezimePisca = @prezimePisca
                                        where pisacID = @id";
                }
                else
                {
                    cmd.CommandText = @"insert into tblPisac (imePisca, prezimePisca) 
                                   values (@imePisca, @prezimePisca)";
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
