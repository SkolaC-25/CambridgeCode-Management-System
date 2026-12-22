using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using CambridgeCode.Data;
namespace CambridgeCode.Forms
{
 
    
    public partial class FrmMain : Form
    {
        private Form aktivnaForma = null;

        private Button aktivnoDugme = null;

        private readonly Color bojaMenija =
            Color.FromArgb(23, 40, 63);

        private readonly Color bojaAktivnogDugmeta =
            Color.FromArgb(37, 99, 235);


        // KONSTRUKTOR

        public FrmMain()
        {
            InitializeComponent();
        }

        private void UcitajKontrolnuTablu()
        {
            try
            {
                DataSet skupPodataka =
                    KontrolnaTablaPodaci.UcitajPodatke();

                DataRow red =
                    skupPodataka.Tables["statistika"].Rows[0];

                // Prikaz statistickih podataka

                lblBrojPolaznika.Text =
                    red["BrojPolaznika"].ToString();

                lblBrojKurseva.Text =
                    red["BrojKurseva"].ToString();

                lblBrojPredavaca.Text =
                    red["BrojPredavaca"].ToString();

                // Prikaz kurseva

                dgvKursevi.AutoGenerateColumns = true;

                dgvKursevi.DataSource =
                    skupPodataka.Tables["kursevi"];

                // Podesavanje naziva kolona

                dgvKursevi.Columns["kursId"].HeaderText = "ID";

                dgvKursevi.Columns["naziv"].HeaderText =
                    "Naziv kursa";

                dgvKursevi.Columns["jezik"].HeaderText = "Jezik";

                // Podesavanje odnosa sirina kolona

                dgvKursevi.Columns["kursId"].FillWeight = 15;
                dgvKursevi.Columns["naziv"].FillWeight = 60;
                dgvKursevi.Columns["jezik"].FillWeight = 25;

                dgvKursevi.DefaultCellStyle.NullValue = "—";

                dgvKursevi.ClearSelection();

                // Statusna linija

                lblStatus.ForeColor = Color.FromArgb(22, 130, 70);

                lblStatus.Text =
                    "CMT baza - podaci uspešno učitani";
            }
            catch (SqlException ex)
            {
                lblBrojPolaznika.Text = "—";
                lblBrojKurseva.Text = "—";
                lblBrojPredavaca.Text = "—";

                dgvKursevi.DataSource = null;

                lblStatus.ForeColor = Color.Red;

                lblStatus.Text = "Greška pri pristupu bazi";

                MessageBox.Show(
                    "Greška prilikom učitavanja podataka:\n" +
                    ex.Message,
                    "Greška",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        // POKRETANJE GLAVNE FORME

        private void FrmMain_Load(object sender, EventArgs e)
        {
            PrikaziPocetnu();
        }


        // OZNACAVANJE AKTIVNOG DUGMETA

        private void OznaciAktivnoDugme(Button dugme)
        {
            if (aktivnoDugme != null)
            {
                aktivnoDugme.BackColor = bojaMenija;
            }

            aktivnoDugme = dugme;

            aktivnoDugme.BackColor =
                bojaAktivnogDugmeta;
        }


        // ZATVARANJE AKTIVNE FORME

        private bool ZatvoriAktivnuFormu()
        {
            if (aktivnaForma != null)
            {
                if (!aktivnaForma.IsDisposed)
                {
                    aktivnaForma.Close();

                    if (!aktivnaForma.IsDisposed)
                    {
                        return false;
                    }
                }

                aktivnaForma = null;
            }

            return true;
        }


        // OTVARANJE FORME UNUTAR PANELA

        private void OtvoriFormu(Form forma, Button dugme)
        {
            if (aktivnoDugme == dugme &&
                aktivnaForma != null &&
                !aktivnaForma.IsDisposed)
            {
                forma.Dispose();
                return;
            }

            if (!ZatvoriAktivnuFormu())
            {
                forma.Dispose();
                return;
            }

            pnlPocetna.Hide();

            aktivnaForma = forma;

            forma.TopLevel = false;

            forma.FormBorderStyle =
                FormBorderStyle.None;

            forma.Dock = DockStyle.Fill;

            pnlSadrzaj.Controls.Add(forma);

            forma.BringToFront();

            forma.Show();

            OznaciAktivnoDugme(dugme);
        }


        // PRIKAZ KONTROLNE TABLE

        private void PrikaziPocetnu()
        {
            if (!ZatvoriAktivnuFormu())
            {
                return;
            }

            pnlPocetna.Show();

            pnlPocetna.BringToFront();

            OznaciAktivnoDugme(btnPocetna);
            UcitajKontrolnuTablu();
        }

        
            // DUGME - POCETNA STRANA
        private void btnPocetna_Click_1(object sender, EventArgs e)
            {
                PrikaziPocetnu();
            }
               

        // DUGME - DODAVANJE POLAZNIKA

        private void btnDodavanje_Click(
            object sender, EventArgs e)
        {
            OtvoriFormu(
                new FrmDodavanjePolaznika(),
                btnDodavanje);
        }

        private void btnIspis_Click(object sender, EventArgs e)
        {
            OtvoriFormu(
                new FrmIspisPolaznika(),
                btnIspis);
        }

        private void btnIzmena_Click(object sender, EventArgs e)
        {
            OtvoriFormu(
               new FrmIzmenaPolaznika(),
               btnIzmena);

        }

        private void btnPregled_Click(object sender, EventArgs e)
        {
            OtvoriFormu(
               new FrmPregledPolaznika(),
               btnPregled);
        }

        private void btnKursevi_Click(object sender, EventArgs e)
        {
            OtvoriFormu(
               new FrmKursevi(),
               btnKursevi);

        }

        private void btnOcena_Click(object sender, EventArgs e)
        {
            OtvoriFormu(
              new FrmOcene(),
              btnOcena);

        }

        private void btnPrebacivanje_Click(object sender, EventArgs e)
        {
            OtvoriFormu(
             new FrmPrebacivanje(),
             btnPrebacivanje);
        }
    }
}

