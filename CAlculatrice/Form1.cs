using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Calculatrice
{
    public partial class frm_Calculatrice : Form
    {
        // Déclaration du composant ErrorProvider
        private ErrorProvider errorProvider1;
        private TextBox tbx_Operande1;
        private TextBox tbx_Operande2;
        private TextBox tbx_Resultat;

        public frm_Calculatrice(TextBox tbx_Operande1, TextBox tbx_Operande2, TextBox tbx_Resultat)
        {
            InitializeComponent();

            // Instanciation du ErrorProvider
            errorProvider1 = new ErrorProvider();
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            // Association des événements
            this.tbx_Operande1 = tbx_Operande1;
            this.tbx_Operande2 = tbx_Operande2;
            this.tbx_Resultat = tbx_Resultat;

#pragma warning disable CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
            this.tbx_Operande1.KeyPress += tbx_Operande1_KeyPress;
#pragma warning restore CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
#pragma warning disable CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
            this.tbx_Operande2.KeyPress += tbx_Operande2_KeyPress;
#pragma warning restore CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
#pragma warning disable CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
            this.tbx_Operande1.Validating += tbx_Operande1_Validating;
#pragma warning restore CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
#pragma warning disable CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
            this.tbx_Operande2.Validating += tbx_Operande2_Validating;
#pragma warning restore CS8622 // La nullabilité des types référence dans le type du paramètre ne correspond pas au délégué cible (probablement en raison des attributs de nullabilité).
        }

        private void InitializeComponent()
        {
            //throw new NotImplementedException();
        }

        // Méthodes de calcul
        private void btn_Addition_Click(object sender, EventArgs e)
        {
            if (ValiderFormulaire())
            {
                int operande1 = Convert.ToInt32(tbx_Operande1.Text);
                int operande2 = Convert.ToInt32(tbx_Operande2.Text);
                tbx_Resultat.Text = (operande1 + operande2).ToString();
            }
        }

        private void btn_Soustraction_Click(object sender, EventArgs e)
        {
            if (ValiderFormulaire())
            {
                int operande1 = Convert.ToInt32(tbx_Operande1.Text);
                int operande2 = Convert.ToInt32(tbx_Operande2.Text);
                tbx_Resultat.Text = (operande1 - operande2).ToString();
            }
        }

        private void btn_Multiplication_Click(object sender, EventArgs e)
        {
            if (ValiderFormulaire())
            {
                int operande1 = Convert.ToInt32(tbx_Operande1.Text);
                int operande2 = Convert.ToInt32(tbx_Operande2.Text);
                tbx_Resultat.Text = (operande1 * operande2).ToString();
            }
        }

        private void btn_Division_Click(object sender, EventArgs e)
        {
            if (ValiderFormulaire())
            {
                int operande1 = Convert.ToInt32(tbx_Operande1.Text);
                int operande2 = Convert.ToInt32(tbx_Operande2.Text);
                if (operande2 != 0)
                    tbx_Resultat.Text = (operande1 / operande2).ToString();
                else
                    errorProvider1.SetError((Control)tbx_Operande2, "Division par zéro interdite.");
            }
        }

        // Validation au niveau du champ : filtrage des caractères
        private void tbx_Operande1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void tbx_Operande2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        // Validation à la perte de focus
        private void tbx_Operande1_Validating(object sender, CancelEventArgs e)
        {
            if (!int.TryParse(tbx_Operande1.Text, out _))
            {
                errorProvider1.SetError((Control)tbx_Operande1, "Veuillez entrer un entier valide.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError((Control)tbx_Operande1, "");
            }
        }

        private void tbx_Operande2_Validating(object sender, CancelEventArgs e)
        {
            if (!int.TryParse(tbx_Operande2.Text, out _))
            {
                errorProvider1.SetError((Control)tbx_Operande2, "Veuillez entrer un entier valide.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError((Control)tbx_Operande2, "");
            }
        }

        // Validation globale du formulaire
        private bool ValiderFormulaire()
        {
            bool valide = true;

            if (!int.TryParse(tbx_Operande1.Text, out _))
            {
                errorProvider1.SetError((Control)tbx_Operande1, "Champ invalide.");
                valide = false;
            }

            if (!int.TryParse(tbx_Operande2.Text, out _))
            {
                errorProvider1.SetError((Control)tbx_Operande2, "Champ invalide.");
                valide = false;
            }

            return valide;
        }
    }
}
