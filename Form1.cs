using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace cifrario_cesare
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_n1_Click(object sender, EventArgs e)
        {
            int chiave;
            string frase,risultato;

            chiave = 0;
            frase = txt_n1.Text;

            chiave = Convert.ToInt32(txt_n2.Text);

            char[] caratteri = frase.ToCharArray();

            for (int i = 0; i < caratteri.Length; i++)
            {
                char lettera = caratteri[i];

                if (char.IsUpper(lettera))
                {
                    lettera = (char)(((lettera - 'A' + chiave) % 26 + 26) % 26 + 'A');
                }
                else if (char.IsLower(lettera))
                {
                    lettera = (char)(((lettera - 'a' + chiave) % 26 + 26) % 26 + 'a');
                }

                caratteri[i] = lettera;
            }
            lbl_n5.Text = new string(caratteri);
        }

        private void btn_n2_Click(object sender, EventArgs e)
        {
<<<<<<< HEAD
            chiave = 0;
            frase = txt_n1.Text;

            chiave = Convert.ToInt32(txt_n2.Text);

=======
            int chiave;
            string frase;

            chiave = 0;
            frase = txt_n3.Text;

            chiave = Convert.ToInt32(txt_n4.Text);

>>>>>>> 3dbf70a6a2a218638d7d8401c06495fa9ef85771
            char[] caratteri = frase.ToCharArray();

            for (int i = 0; i < caratteri.Length; i++)
            {
                char lettera = caratteri[i];

                if (char.IsUpper(lettera))
                {
<<<<<<< HEAD
                    // Cambiato il + con il - prima di "chiave" per andare a ritroso
=======
>>>>>>> 3dbf70a6a2a218638d7d8401c06495fa9ef85771
                    lettera = (char)(((lettera - 'A' - chiave) % 26 + 26) % 26 + 'A');
                }
                else if (char.IsLower(lettera))
                {
<<<<<<< HEAD
                    // Cambiato il + con il - prima di "chiave" per andare a ritroso
=======
>>>>>>> 3dbf70a6a2a218638d7d8401c06495fa9ef85771
                    lettera = (char)(((lettera - 'a' - chiave) % 26 + 26) % 26 + 'a');
                }

                caratteri[i] = lettera;
            }

<<<<<<< HEAD
            lbl_n5.Text = new string(caratteri);
=======
            lbl_n11.Text = new string(caratteri);
>>>>>>> 3dbf70a6a2a218638d7d8401c06495fa9ef85771
        }

        private void btn_n3_Click(object sender, EventArgs e)
        {
            string frase, chiaveStringa, risultato;

            frase = txt_n5.Text;
            chiaveStringa = txt_n6.Text;

            if (string.IsNullOrEmpty(chiaveStringa))
            {
                chiaveStringa = "CHIAVE";
            }

            char[] caratteri = frase.ToCharArray();

            for (int i = 0; i < caratteri.Length; i++)
            {
                char lettera = caratteri[i];

                if (!char.IsLetter(lettera))
                {
                    continue;
                }
                char letteraChiave = chiaveStringa[i % chiaveStringa.Length];

                int spostamento;
                if (char.IsUpper(letteraChiave))
                {
                    spostamento = letteraChiave - 'A';
                }
                else
                {
                    spostamento = letteraChiave - 'a';
                }

                if (char.IsUpper(lettera))
                {
                    lettera = (char)(((lettera - 'A' + spostamento) % 26 + 26) % 25 + 'A');
                }
                else
                {
                    lettera = (char)(((lettera - 'a' + spostamento) % 26 + 26) % 25 + 'a');
                }

                caratteri[i] = lettera;
            }
            lbl_n20.Text = new string(caratteri);
        }

        private void btn_n4_Click(object sender, EventArgs e)
        {
            string frase, chiaveStringa, risultato;

            frase = txt_n7.Text;
            chiaveStringa = txt_n8.Text;

            if (string.IsNullOrEmpty(chiaveStringa))
            {
                chiaveStringa = "CHIAVE";
            }

            char[] caratteri = frase.ToCharArray();

            for (int i = 0; i < caratteri.Length; i++)
            {
                char lettera = caratteri[i];

                if (!char.IsLetter(lettera))
                {
                    continue;
                }

                char letteraChiave = chiaveStringa[i % chiaveStringa.Length];

                int spostamento;
                if (char.IsUpper(letteraChiave))
                {
                    spostamento = letteraChiave - 'A';
                }
                else
                {
                    spostamento = letteraChiave - 'a';
                }

                if (char.IsUpper(lettera))
                {
                    lettera = (char)(((lettera - 'A' - spostamento) % 26 + 26) % 27 + 'A');
                }
                else
                {
                    lettera = (char)(((lettera - 'a' - spostamento) % 26 + 26) % 27 + 'a');
                }

                caratteri[i] = lettera;
            }
            lbl_n25.Text = new string(caratteri);
        }
    }
}       

