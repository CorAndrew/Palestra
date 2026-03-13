using System;
using System.IO;
using System.Windows.Forms;

namespace Palestra
{
    public partial class Form1 : Form
    {
        // Array di massimo 10 elementi
        Allenamenti[] workout = new Allenamenti[10];
        int pos = 0;
        string path= "allenamenti.txt";

        struct Allenamenti
        {
            public int durata;
            public string tipo;
            public string luogo;

            public Allenamenti(int d, string t, string l)
            {
                durata = d;
                tipo = t;
                luogo = l;
            }
        }

        public Form1()
        {
            InitializeComponent();
        }
        private void txtDurata_KeyDown(object sender, KeyEventArgs e)

        {

            bool isNumber = (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) || (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9);

            bool isControl = (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete);

            if (!isNumber && !isControl) e.SuppressKeyPress = true;

        }



        private void txtLuogo_KeyPress(object sender, KeyPressEventArgs e)

        {

            if (char.IsDigit(e.KeyChar))

            {

                e.Handled = true;

            }

        }

        // Lettura da file all'avvio
        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(path))
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    string riga;
                    // Si ferma a 5 allenamenti totali
                    while ((riga = sr.ReadLine()) != null && pos < 5)
                    {
                        string[] dati = riga.Split(';');
                        if (dati.Length == 3)
                        {
                            // Estrazione dei dati
                            int durata = Convert.ToInt32(dati[0]);
                            string tipo = dati[1];
                            string luogo = dati[2];

                            string rigaInizio = ($"Durata: {durata} | Tipo: {tipo} | Luogo: {luogo}");
                            listBox1.Items.Add(rigaInizio);
                            workout[pos] = new Allenamenti(Convert.ToInt32(dati[0]), dati[1], dati[2]);
                            pos++;
                        }
                    }
                }
                MessageBox.Show("Dati caricati da file!");
            }
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            // Controllo limite di 5 inserimenti totali e durata != -1
            if (pos < 5)
            {
                int durataInserita = Convert.ToInt32(txtDurata.Text);

                if (durataInserita == -1)
                {
                    MessageBox.Show("Inserimento terminato");
                    return;
                }

                if (txtDurata.Text != "" && txtLuogo.Text != "" && comboTipo.SelectedItem != null)
                {
                    string riga = ($"Durata: {durataInserita} | Tipo: {comboTipo.SelectedItem} |Luogo: {txtLuogo.Text}");
                    listBox1.Items.Add(riga);
                    workout[pos] = new Allenamenti(durataInserita, comboTipo.SelectedItem.ToString(), txtLuogo.Text);
                    pos++;

                    // Salvataggio automatico ad ogni inserimento
                    Salva();

                    txtDurata.Clear();
                    txtLuogo.Clear();
                }
            }
            else
            {
                MessageBox.Show("Limite di 5 allenamenti raggiunto!");
            }
        }

        private void Salva()
        {
            using (StreamWriter sw = new StreamWriter(path, true))
            {
                for (int i = 0; i < pos; i++)
                {
                    sw.WriteLine($"{workout[i].durata};{workout[i].tipo};{workout[i].luogo}");
                }
            }
        }


        // Numero allenamenti per tipo
        private void btnTipo_Click(object sender, EventArgs e)
        {
            int c = 0, p = 0, n = 0;
            for (int i = 0; i < pos; i++)
            {
                if (workout[i].tipo == "Corsa")
                {
                    c++;
                }
                else if (workout[i].tipo == "Pesi")
                {
                    p++;
                }
                else if (workout[i].tipo == "Nuoto")
                {
                    n++;
                }
            }
            MessageBox.Show($"Corsa: {c}\nPesi: {p}\nNuoto: {n}", "Conteggio Tipi");
        }

        // Durata massima per tipo
        private void btnMassimo_Click(object sender, EventArgs e)
        {
            int maxC = 0, maxP = 0, maxN = 0;
            for (int i = 0; i < pos; i++)
            {
                if (workout[i].tipo == "Corsa" && workout[i].durata > maxC) maxC = workout[i].durata;
                if (workout[i].tipo == "Pesi" && workout[i].durata > maxP) maxP = workout[i].durata;
                if (workout[i].tipo == "Nuoto" && workout[i].durata > maxN) maxN = workout[i].durata;
            }
            MessageBox.Show($"Max Corsa: {maxC} min\nMax Pesi: {maxP} min\nMax Nuoto: {maxN} min", "Durate Massime");
        }

        // Elenco luoghi
        private void btnLuogo_Click(object sender, EventArgs e)
        {
            string elenco = "Allenamenti lunghi svolti in:\n";
            for (int i = 0; i < pos; i++)
            {
                if (workout[i].durata >= 40)
                {
                    elenco += "- " + workout[i].luogo + "\n";
                }
            }
            MessageBox.Show(elenco);
        }

        // Sequenza di tre consecutivi dello stesso tipo e media aritmetica
        private void btnSequenze_Click(object sender, EventArgs e)
        {
            bool trovata = false;
            for (int i = 0; i < pos - 2; i++)
            {
                // Stesso tipo per tutti e tre
                if (workout[i].tipo == workout[i + 1].tipo && workout[i + 1].tipo == workout[i + 2].tipo)
                {
                    // Media aritmetica
                    if ((double)(workout[i].durata + workout[i + 2].durata) / 2 == workout[i + 1].durata)
                    {
                        MessageBox.Show($"Sequenza trovata!\n1°: {workout[i].durata} min\n2°: {workout[i + 1].durata} min\n3°: {workout[i + 2].durata} min");
                        trovata = true;
                    }
                }
            }
            if (!trovata)
            {
                MessageBox.Show("Nessuna sequenza di tre allenamenti trovata.");
            }
        }
    }
}