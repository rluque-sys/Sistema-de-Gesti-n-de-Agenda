namespace APLICACION_SW
{
    partial class VALIDADOR
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.NUMERO = new System.Windows.Forms.Button();
            this.TEXTO = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbNUMERO = new System.Windows.Forms.TextBox();
            this.tbTEXTO = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // NUMERO
            // 
            this.NUMERO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.NUMERO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NUMERO.Location = new System.Drawing.Point(270, 41);
            this.NUMERO.Name = "NUMERO";
            this.NUMERO.Size = new System.Drawing.Size(75, 23);
            this.NUMERO.TabIndex = 0;
            this.NUMERO.Text = "NUMERO";
            this.NUMERO.UseVisualStyleBackColor = false;
            // 
            // TEXTO
            // 
            this.TEXTO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.TEXTO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TEXTO.Location = new System.Drawing.Point(270, 107);
            this.TEXTO.Name = "TEXTO";
            this.TEXTO.Size = new System.Drawing.Size(75, 23);
            this.TEXTO.TabIndex = 1;
            this.TEXTO.Text = "TEXTO";
            this.TEXTO.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(29, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "NUMEROS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(32, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "TEXTO";
            // 
            // tbNUMERO
            // 
            this.tbNUMERO.Location = new System.Drawing.Point(118, 34);
            this.tbNUMERO.Multiline = true;
            this.tbNUMERO.Name = "tbNUMERO";
            this.tbNUMERO.Size = new System.Drawing.Size(146, 26);
            this.tbNUMERO.TabIndex = 4;
            this.tbNUMERO.TextChanged += new System.EventHandler(this.tbNUMERO_TextChanged);
            this.tbNUMERO.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumeroValidar);
            // 
            // tbTEXTO
            // 
            this.tbTEXTO.Location = new System.Drawing.Point(118, 107);
            this.tbTEXTO.Multiline = true;
            this.tbTEXTO.Name = "tbTEXTO";
            this.tbTEXTO.Size = new System.Drawing.Size(141, 26);
            this.tbTEXTO.TabIndex = 5;
            this.tbTEXTO.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextoValidacion);
            // 
            // VALIDADOR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Red;
            this.ClientSize = new System.Drawing.Size(369, 188);
            this.Controls.Add(this.tbTEXTO);
            this.Controls.Add(this.tbNUMERO);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TEXTO);
            this.Controls.Add(this.NUMERO);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "VALIDADOR";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VALIDADOR";
            this.Load += new System.EventHandler(this.VALIDADOR_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button NUMERO;
        private System.Windows.Forms.Button TEXTO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbNUMERO;
        private System.Windows.Forms.TextBox tbTEXTO;
    }
}