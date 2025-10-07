
namespace CAlculatrice
{
    public partial class frm_Calculatrice : Form
    {
        ErrorProvider errorProvider1; // déclaration seulement

        public frm_Calculatrice()
        {
            InitializeComponent();
            errorProvider1 = new ErrorProvider(); // instanciation ici, après l'initialisation du formulaire
        }

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lbl_Titre = new Label();
            lbl_Operande1 = new Label();
            lbl_Operande2 = new Label();
            lbl_Resultat = new Label();
            tbx_Operande1 = new TextBox();
            tbx_Operande2 = new TextBox();
            tbx_Resultat = new TextBox();
            btn_Soustraction = new Button();
            btn_Multiplication = new Button();
            btn_Addition = new Button();
            errorProvider2 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider2).BeginInit();
            SuspendLayout();
            // 
            // lbl_Titre
            // 
            lbl_Titre.AutoSize = true;
            lbl_Titre.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lbl_Titre.Location = new Point(33, 21);
            lbl_Titre.Name = "lbl_Titre";
            lbl_Titre.Size = new Size(190, 41);
            lbl_Titre.TabIndex = 0;
            lbl_Titre.Text = "Calculatrice ";
            // 
            // lbl_Operande1
            // 
            lbl_Operande1.AutoSize = true;
            lbl_Operande1.Location = new Point(12, 75);
            lbl_Operande1.Name = "lbl_Operande1";
            lbl_Operande1.Size = new Size(68, 15);
            lbl_Operande1.TabIndex = 1;
            lbl_Operande1.Text = "Opérande 1";
            // 
            // lbl_Operande2
            // 
            lbl_Operande2.AutoSize = true;
            lbl_Operande2.Location = new Point(12, 111);
            lbl_Operande2.Name = "lbl_Operande2";
            lbl_Operande2.Size = new Size(71, 15);
            lbl_Operande2.TabIndex = 2;
            lbl_Operande2.Text = "Opérande 2 ";
            // 
            // lbl_Resultat
            // 
            lbl_Resultat.AutoSize = true;
            lbl_Resultat.Font = new Font("Segoe UI", 10F);
            lbl_Resultat.Location = new Point(12, 143);
            lbl_Resultat.Name = "lbl_Resultat";
            lbl_Resultat.Size = new Size(62, 19);
            lbl_Resultat.TabIndex = 3;
            lbl_Resultat.Text = "Résultat ";
            // 
            // tbx_Operande1
            // 
            tbx_Operande1.Location = new Point(109, 67);
            tbx_Operande1.Name = "tbx_Operande1";
            tbx_Operande1.Size = new Size(186, 23);
            tbx_Operande1.TabIndex = 4;
            // 
            // tbx_Operande2
            // 
            tbx_Operande2.Location = new Point(109, 103);
            tbx_Operande2.Name = "tbx_Operande2";
            tbx_Operande2.Size = new Size(186, 23);
            tbx_Operande2.TabIndex = 5;
            // 
            // tbx_Resultat
            // 
            tbx_Resultat.Enabled = false;
            tbx_Resultat.Location = new Point(109, 135);
            tbx_Resultat.Name = "tbx_Resultat";
            tbx_Resultat.Size = new Size(186, 23);
            tbx_Resultat.TabIndex = 6;
            // 
            // btn_Soustraction
            // 
            btn_Soustraction.Location = new Point(109, 200);
            btn_Soustraction.Name = "btn_Soustraction";
            btn_Soustraction.Size = new Size(65, 56);
            btn_Soustraction.TabIndex = 7;
            btn_Soustraction.Text = "-";
            btn_Soustraction.UseVisualStyleBackColor = true;
            btn_Soustraction.Click += btn_Soustraction_Click;
            // 
            // btn_Multiplication
            // 
            btn_Multiplication.Location = new Point(204, 200);
            btn_Multiplication.Name = "btn_Multiplication";
            btn_Multiplication.Size = new Size(65, 56);
            btn_Multiplication.TabIndex = 8;
            btn_Multiplication.Text = "*";
            btn_Multiplication.UseVisualStyleBackColor = true;
            btn_Multiplication.Click += btn_Multiplication_Click;
            // 
            // btn_Addition
            // 
            btn_Addition.Location = new Point(12, 200);
            btn_Addition.Name = "btn_Addition";
            btn_Addition.Size = new Size(65, 56);
            btn_Addition.TabIndex = 9;
            btn_Addition.Text = "+";
            btn_Addition.UseVisualStyleBackColor = true;
            btn_Addition.Click += btn_Addition_Click;
            // 
            // errorProvider2
            // 
            errorProvider2.ContainerControl = this;
            // 
            // frm_Calculatrice
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(339, 316);
            Controls.Add(btn_Addition);
            Controls.Add(btn_Multiplication);
            Controls.Add(btn_Soustraction);
            Controls.Add(tbx_Resultat);
            Controls.Add(tbx_Operande2);
            Controls.Add(tbx_Operande1);
            Controls.Add(lbl_Resultat);
            Controls.Add(lbl_Operande2);
            Controls.Add(lbl_Operande1);
            Controls.Add(lbl_Titre);
            Name = "frm_Calculatrice";
            Text = "Calculatrice ";
            ((System.ComponentModel.ISupportInitialize)errorProvider2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btn_Addition_Click(object sender, EventArgs e)
        {
           // throw new NotImplementedException();
        }

        private void btn_Soustraction_Click(object sender, EventArgs e)
        {
            //throw new NotImplementedException();
        }

        private void btn_Multiplication_Click(object sender, EventArgs e)
        {
            //throw new NotImplementedException();
        }

        #endregion

        private Label lbl_Titre;
        private Label lbl_Operande1;
        private Label lbl_Operande2;
        private Label lbl_Resultat;
        private TextBox tbx_Operande1;
        private TextBox tbx_Operande2;
        private TextBox tbx_Resultat;
        private Button btn_Soustraction;
        private Button btn_Multiplication;
        private Button btn_Addition;
        private ErrorProvider errorProvider2;
    }
}
