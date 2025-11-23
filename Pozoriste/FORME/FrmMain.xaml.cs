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
    public partial class FrmMain : Window
    {
        string ucitanaTabela = "";
        Konekcija kon = new Konekcija();
        SqlConnection konekcija = new SqlConnection();
        bool azuriraj;
        #region
        static string gledalacSelect = @"select gledalacID as ID, imeGled as IME, prezimeGled as PREZIME, gdresaGled as Adresa, 
                                    gradGled as Grad, kontaktGled as Kontakt, jmbgGled as JMBG from tblGledalac";
        static string glumacSelect = @"select glumacID as ID, imeGlum as IME, prezimeGlum as PREZIME, adresaGlum as Adresa, 
                                    gradGlum as Grad, kontaktGlum as Kontakt, brSale as Predstava from tblGlumac
                                    join tblPredstava on tblGlumac.predstavaID=tblPredstava.predstavaID ";
        static string kartaSelect = @"select kartaID as ID, brKarte as 'Broj karte', brSjedista as 'Broj sjedista', cijenaKarte as 'Cijena', 
                                    iznosPopusta as 'Popust', brSale as 'Broj predstave' from tblKarta join tblPredstava on tblPredstava.predstavaID=tblKarta.predstavaID";
        static string korisnikSelect = @"select korisnikID as ID, imeKor as IME, prezimeKor as PREZIME, adresaKor as Adresa, 
                                        gradKor as Grad, kontaktKor as Kontakt, jmbgKor as JMBG from tblKorisnik";
        static string pisacSelect = @"select pisacID as ID, imePisca as IME, prezimePisca as PREZIME from tblPisac";
        static string repertoarSelect = @"select repertoarID as ID, vrijemeRep as 'Datum vazenja', brPredstava as 'Broj predstava', 
                                        imeKor + prezimeKor as 'Vlasnik repertoara' from tblRepertoar join tblKorisnik on tblKorisnik.korisnikID=tblRepertoar.korisnikID";
        static string umjetnickoDjeloSelect = @"select umjetnickoDjeloID as ID, nazivDjela as 'Naziv djela', zanr as Zanr, godinaNastanka as 'Godina nastanka', 
                                    imePisca + prezimePisca as Pisac from tblUmjetnickoDjelo join tblPisac on tblPisac.pisacID=tblUmjetnickoDjelo.pisacID";
        static string predstavaSelect = @"select predstavaID as ID, brSale as 'Broj sale', vrijemePocetka as 'Datum izvodjenja', 
                                    nazivDjela as 'Naziv komada', brPredstava as 'Broj repertoara' from tblPredstava join tblUmjetnickoDjelo on tblUmjetnickoDjelo.umjetnickoDjeloID=tblPredstava.umjetnickoDjeloID
                                    join tblRepertoar on tblRepertoar.repertoarID=tblPredstava.repertoarID";
        static string sjedistaSelect = @"select sjedistaID as ID, brSjedista as 'Broj sjedista', tipSjedista as 'Tip sjedista', zauzeto as 'Zauzeto', 
                                    brSale as 'Broj Predstave' from tblSjedista join tblPredstava on tblSjedista.predstavaID=tblPredstava.predstavaID";
        #endregion
        #region
        string selectUslovGledalac = @"select * from tblGledalac where gledalacID=";
        string selectUslovGlumac = @"select * from tblGlumac where glumacID=";
        string selectUslovKarta = @"select * from tblKarta where kartaID=";
        string selectUslovKorisnik = @"select * from tblKorisnik where korisnikID=";
        string selectUslovPisac = @"select * from tblPisac where pisacID=";
        string selectUslovPredstava = @"select * from tblPredstava where predstavaID=";
        string selectUslovRepertoar = @"select * from tblRepertoar where repertoarID=";
        string selectUslovSjedista = @"select * from tblSjedista where sjedistaID=";
        string selectUslovUmjetnickoDjelo = @"select * from tblUmjetnickoDjelo where umjetnickoDjeloID=";
        #endregion
        #region
        string gledalacDelete = @"delete from tblGledalac where gledalacID=";
        string glumacDelete = @"delete from tblGlumac where glumacID=";
        string kartaDelete = @"delete from tblKarta where kartaID=";
        string korisnikDelete = @"delete from tblKorisnik where korisnikID=";
        string pisacDelete = @"delete from tblPisac where pisacID=";
        string predstavaDelete = @"delete from tblPredstava where predstavaID=";
        string repertoarDelete = @"delete from tblRepertoar where repertoarID=";
        string sjedistaDelete = @"delete from tblSjedista where sjedistaID=";
        string umjetnickoDjeloDelete = @"delete from tblUmjetnickoDjelo where umjetnickoDjeloID=";
        #endregion

        public FrmMain()
        {
            InitializeComponent();
            konekcija = kon.KreirajKonekciju();
            UcitajPodatke(dataGridCentralni, pisacSelect);
        }

        private void UcitajPodatke(DataGrid grid, string selectUpit)
        {
            try
            {
                SqlDataAdapter dataAdapter = new SqlDataAdapter(selectUpit, konekcija);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                if (grid != null)
                {
                    grid.ItemsSource = dt.DefaultView;
                }
                ucitanaTabela = selectUpit;
                dt.Dispose();
                dataAdapter.Dispose();
            }
            catch (SqlException)
            {
                MessageBox.Show("Neuspjesno ucitani podaci", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnGlumac_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, glumacSelect);
        }

        private void btnKarte_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, kartaSelect);
        }

        private void btnPisci_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, pisacSelect);
        }

        private void btnPredstave_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, predstavaSelect);
        }

        private void btnKorisnici_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, korisnikSelect);
        }

        private void btnSjedista_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, sjedistaSelect);
        }

        private void btnUmjetnickoDjelo_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, umjetnickoDjeloSelect);
        }

        private void btnRepertoar_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, repertoarSelect);
        }
        private void btnGledaoci_Click(object sender, RoutedEventArgs e)
        {
            UcitajPodatke(dataGridCentralni, gledalacSelect);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Window window;
            if (ucitanaTabela.Equals(gledalacSelect))
            {
                window = new FrmGledalac();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, gledalacSelect);
            }
            else if (ucitanaTabela.Equals(glumacSelect))
            {
                window = new FrmGlumac();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, glumacSelect);
            }
            else if (ucitanaTabela.Equals(kartaSelect))
            {
                window = new FrmKarta();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, kartaSelect);
            }
            else if (ucitanaTabela.Equals(pisacSelect))
            {
                window = new FrmPisac();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, pisacSelect);
            }
            else if (ucitanaTabela.Equals(predstavaSelect))
            {
                window = new FrmPredstava();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, predstavaSelect);
            }
            else if (ucitanaTabela.Equals(korisnikSelect))
            {
                window = new FrmKorisnik();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, korisnikSelect);
            }
            else if (ucitanaTabela.Equals(sjedistaSelect))
            {
                window = new FrmSjedista();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, sjedistaSelect);
            }
            else if (ucitanaTabela.Equals(umjetnickoDjeloSelect))
            {
                window = new FrmUmjetnickoDjelo();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, umjetnickoDjeloSelect);
            }
            else if (ucitanaTabela.Equals(repertoarSelect))
            {
                window = new FrmRepertoar();
                window.ShowDialog();
                UcitajPodatke(dataGridCentralni, repertoarSelect);
            }
        }
        private void PopuniFormu(DataGrid grid, string stringUslov)
        {
            try
            {
                konekcija.Open();
                azuriraj = true;
                DataRowView red = (DataRowView)grid.SelectedItems[0];
                SqlCommand cmd = new SqlCommand
                {
                    Connection = konekcija
                };
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = red["ID"];
                cmd.CommandText = stringUslov + "@id";
                SqlDataReader citac = cmd.ExecuteReader();
                cmd.Dispose();
                if (citac.Read())
                {
                    if (ucitanaTabela.Equals(gledalacSelect))
                    {
                        FrmGledalac prozorGledalac = new FrmGledalac(azuriraj, red);
                        prozorGledalac.txtImeGled.Text = citac["imeGled"].ToString();
                        prozorGledalac.txtPrezimeGled.Text = citac["prezimeGled"].ToString();
                        prozorGledalac.txtAdresaGled.Text = citac["gdresaGled"].ToString();
                        prozorGledalac.txtGradGled.Text = citac["gradGled"].ToString();
                        prozorGledalac.txtKontaktGled.Text = citac["kontaktGled"].ToString();
                        prozorGledalac.txtJmbgGled.Text = citac["jmbgGled"].ToString();
                        prozorGledalac.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(glumacSelect))
                    {
                        FrmGlumac prozorGlumac = new FrmGlumac(azuriraj, red);
                        prozorGlumac.txtImeGlum.Text = citac["imeGlum"].ToString();
                        prozorGlumac.txtPrezimeGlum.Text = citac["prezimeGlum"].ToString();
                        prozorGlumac.txtAdresaGlum.Text = citac["adresaGlum"].ToString();
                        prozorGlumac.txtGradGlum.Text = citac["gradGlum"].ToString();
                        prozorGlumac.txtKontaktGlum.Text = citac["kontaktGlum"].ToString();
                        prozorGlumac.cbPredstavaGlum.SelectedValue = citac["predstavaID"];
                        prozorGlumac.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(kartaSelect))
                    {
                        FrmKarta prozorKarta = new FrmKarta(azuriraj, red);
                        prozorKarta.txtBrojKarte.Text = citac["brKarte"].ToString();
                        prozorKarta.txtBrojSjedista.Text = citac["brSjedista"].ToString();
                        prozorKarta.txtCijenaKarte.Text = citac["cijenaKarte"].ToString();
                        prozorKarta.txtPopust.Text = citac["iznosPopusta"].ToString();
                        prozorKarta.cbPredstavaKarte.SelectedValue = citac["predstavaID"];
                        prozorKarta.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(korisnikSelect))
                    {
                        FrmKorisnik prozorKorisnik = new FrmKorisnik(azuriraj, red);
                        prozorKorisnik.txtImeKor.Text = citac["imeKor"].ToString();
                        prozorKorisnik.txtPrezimeKor.Text = citac["prezimeKor"].ToString();
                        prozorKorisnik.txtAdresaKor.Text = citac["adresaKor"].ToString();
                        prozorKorisnik.txtGradKor.Text = citac["gradKor"].ToString();
                        prozorKorisnik.txtKontaktKor.Text = citac["kontaktKor"].ToString();
                        prozorKorisnik.txtJmbgKor.Text = citac["jmbgKor"].ToString();
                        prozorKorisnik.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(pisacSelect))
                    {
                        FrmPisac prozorPisac = new FrmPisac(azuriraj, red);
                        prozorPisac.txtImePisac.Text = citac["imePisca"].ToString();
                        prozorPisac.txtPrezimePisac.Text = citac["prezimePisca"].ToString();
                        prozorPisac.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(predstavaSelect))
                    {
                        FrmPredstava prozorPredstava = new FrmPredstava(azuriraj, red);
                        prozorPredstava.txtBrojPredstave.Text = citac["brSale"].ToString();
                        prozorPredstava.dpDatumPredstave.SelectedDate = (DateTime)citac["vrijemePocetka"];
                        prozorPredstava.cbPozorisniKomad.SelectedValue = citac["umjetnickoDjeloID"];
                        prozorPredstava.cbBrRepertoaraPredstave.SelectedValue = citac["repertoarID"];
                        prozorPredstava.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(repertoarSelect))
                    {
                        FrmRepertoar prozorRepertoar = new FrmRepertoar(azuriraj, red);
                        prozorRepertoar.dpDatumRepertoara.SelectedDate = (DateTime)citac["vrijemeRep"];
                        prozorRepertoar.txtBrojRepertoara.Text = citac["brPredstava"].ToString();
                        prozorRepertoar.cbVlasnikRepertoara.SelectedValue = citac["korisnikID"];
                        prozorRepertoar.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(sjedistaSelect))
                    {
                        FrmSjedista prozorSjedista = new FrmSjedista(azuriraj, red);
                        prozorSjedista.txtBrojSjedista.Text = citac["brSjedista"].ToString();
                        prozorSjedista.txtTipSjedista.Text = citac["tipSjedista"].ToString();
                        prozorSjedista.cbxZauzeto.IsChecked = (bool)citac["zauzeto"];
                        prozorSjedista.cbSjedistaPredstave.SelectedValue = citac["predstavaID"];
                        prozorSjedista.ShowDialog();
                    }
                    else if (ucitanaTabela.Equals(umjetnickoDjeloSelect))
                    {
                        FrmUmjetnickoDjelo prozorUmjetnickoDjelo = new FrmUmjetnickoDjelo(azuriraj, red);
                        prozorUmjetnickoDjelo.txtNazivDjela.Text = citac["nazivDjela"].ToString();
                        prozorUmjetnickoDjelo.txtZanrDjela.Text = citac["zanr"].ToString();
                        prozorUmjetnickoDjelo.dpGodinaNastankaDjela.SelectedDate = (DateTime)citac["godinaNastanka"];
                        prozorUmjetnickoDjelo.cbPisacDjela.SelectedValue = citac["pisacID"];
                        prozorUmjetnickoDjelo.ShowDialog();
                    }
                }
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Niste selektovali red", "Greska", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                if (konekcija != null)
                {
                    konekcija.Close();
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (ucitanaTabela.Equals(gledalacSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovGledalac);
                UcitajPodatke(dataGridCentralni, gledalacSelect);
            }
            else if (ucitanaTabela.Equals(glumacSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovGlumac);
                UcitajPodatke(dataGridCentralni, glumacSelect);
            }
            else if (ucitanaTabela.Equals(kartaSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovKarta);
                UcitajPodatke(dataGridCentralni, kartaSelect);
            }
            else if (ucitanaTabela.Equals(korisnikSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovKorisnik);
                UcitajPodatke(dataGridCentralni, korisnikSelect);
            }
            else if (ucitanaTabela.Equals(pisacSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovPisac);
                UcitajPodatke(dataGridCentralni, pisacSelect);
            }
            else if (ucitanaTabela.Equals(predstavaSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovPredstava);
                UcitajPodatke(dataGridCentralni, predstavaSelect);
            }
            else if (ucitanaTabela.Equals(repertoarSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovRepertoar);
                UcitajPodatke(dataGridCentralni, repertoarSelect);
            }
            else if (ucitanaTabela.Equals(sjedistaSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovSjedista);
                UcitajPodatke(dataGridCentralni, sjedistaSelect);
            }
            else if (ucitanaTabela.Equals(umjetnickoDjeloSelect))
            {
                PopuniFormu(dataGridCentralni, selectUslovUmjetnickoDjelo);
                UcitajPodatke(dataGridCentralni, umjetnickoDjeloSelect);
            }
        }
    }
}
