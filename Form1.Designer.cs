namespace APLICACION_SW
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.GENERAR = new System.Windows.Forms.Button();
            this.GUARDAR = new System.Windows.Forms.Button();
            this.ABRIR = new System.Windows.Forms.Button();
            this.MOSTRAR = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.ENTRADA = new System.Windows.Forms.TextBox();
            this.pbGUARDAR = new System.Windows.Forms.PictureBox();
            this.pbABRIR = new System.Windows.Forms.PictureBox();
            this.RESULTADO = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbGUARDAR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbABRIR)).BeginInit();
            this.SuspendLayout();
            // 
            // GENERAR
            // 
            this.GENERAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GENERAR.Location = new System.Drawing.Point(555, 19);
            this.GENERAR.Name = "GENERAR";
            this.GENERAR.Size = new System.Drawing.Size(95, 23);
            this.GENERAR.TabIndex = 0;
            this.GENERAR.Text = "GENERAR";
            this.GENERAR.UseVisualStyleBackColor = true;
            this.GENERAR.Click += new System.EventHandler(this.GENERAR_Click);
            // 
            // GUARDAR
            // 
            this.GUARDAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GUARDAR.Location = new System.Drawing.Point(174, 237);
            this.GUARDAR.Name = "GUARDAR";
            this.GUARDAR.Size = new System.Drawing.Size(126, 23);
            this.GUARDAR.TabIndex = 1;
            this.GUARDAR.Text = "GUARDAR";
            this.GUARDAR.UseVisualStyleBackColor = true;
            this.GUARDAR.Click += new System.EventHandler(this.GUARDAR_Click);
            // 
            // ABRIR
            // 
            this.ABRIR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ABRIR.Location = new System.Drawing.Point(377, 237);
            this.ABRIR.Name = "ABRIR";
            this.ABRIR.Size = new System.Drawing.Size(123, 23);
            this.ABRIR.TabIndex = 2;
            this.ABRIR.Text = "ABRIR";
            this.ABRIR.UseVisualStyleBackColor = true;
            this.ABRIR.Click += new System.EventHandler(this.ABRIR_Click);
            // 
            // MOSTRAR
            // 
            this.MOSTRAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MOSTRAR.Location = new System.Drawing.Point(555, 293);
            this.MOSTRAR.Name = "MOSTRAR";
            this.MOSTRAR.Size = new System.Drawing.Size(95, 23);
            this.MOSTRAR.TabIndex = 3;
            this.MOSTRAR.Text = "MOSTRAR";
            this.MOSTRAR.UseVisualStyleBackColor = true;
            this.MOSTRAR.Click += new System.EventHandler(this.MOSTRAR_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(40, 293);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "VALOR QR";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(20, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "INGRESE TEXTO";
            // 
            // ENTRADA
            // 
            this.ENTRADA.BackColor = System.Drawing.SystemColors.HotTrack;
            this.ENTRADA.Location = new System.Drawing.Point(154, 22);
            this.ENTRADA.Name = "ENTRADA";
            this.ENTRADA.Size = new System.Drawing.Size(364, 20);
            this.ENTRADA.TabIndex = 6;
            // 
            // pbGUARDAR
            // 
            this.pbGUARDAR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbGUARDAR.Location = new System.Drawing.Point(164, 88);
            this.pbGUARDAR.Name = "pbGUARDAR";
            this.pbGUARDAR.Size = new System.Drawing.Size(146, 123);
            this.pbGUARDAR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbGUARDAR.TabIndex = 8;
            this.pbGUARDAR.TabStop = false;
            // 
            // pbABRIR
            // 
            this.pbABRIR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pbABRIR.Location = new System.Drawing.Point(365, 88);
            this.pbABRIR.Name = "pbABRIR";
            this.pbABRIR.Size = new System.Drawing.Size(146, 123);
            this.pbABRIR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbABRIR.TabIndex = 9;
            this.pbABRIR.TabStop = false;
            this.pbABRIR.Click += new System.EventHandler(this.pbABRIR_Click);
            // 
            // RESULTADO
            // 
            this.RESULTADO.BackColor = System.Drawing.SystemColors.HotTrack;
            this.RESULTADO.Location = new System.Drawing.Point(154, 295);
            this.RESULTADO.Name = "RESULTADO";
            this.RESULTADO.Size = new System.Drawing.Size(364, 20);
            this.RESULTADO.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(670, 352);
            this.Controls.Add(this.RESULTADO);
            this.Controls.Add(this.pbABRIR);
            this.Controls.Add(this.pbGUARDAR);
            this.Controls.Add(this.ENTRADA);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.MOSTRAR);
            this.Controls.Add(this.ABRIR);
            this.Controls.Add(this.GUARDAR);
            this.Controls.Add(this.GENERAR);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GENERADOR QR";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbGUARDAR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbABRIR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button GENERAR;
        private System.Windows.Forms.Button GUARDAR;
        private System.Windows.Forms.Button ABRIR;
        private System.Windows.Forms.Button MOSTRAR;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox ENTRADA;
        private System.Windows.Forms.PictureBox pbGUARDAR;
        private System.Windows.Forms.PictureBox pbABRIR;
        private System.Windows.Forms.TextBox RESULTADO;
    }
}

