namespace atividade_notas_dos_alunos
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.nomealuno = new System.Windows.Forms.Label();
            this.nota1 = new System.Windows.Forms.Label();
            this.nota2 = new System.Windows.Forms.Label();
            this.nota3 = new System.Windows.Forms.Label();
            this.boxcalcular = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.boxnota1 = new System.Windows.Forms.TextBox();
            this.boxnota2 = new System.Windows.Forms.TextBox();
            this.boxnota3 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.situacaodoaluno = new System.Windows.Forms.Label();
            this.resultado = new System.Windows.Forms.Label();
            this.visualmedia = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // nomealuno
            // 
            this.nomealuno.AutoSize = true;
            this.nomealuno.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nomealuno.Location = new System.Drawing.Point(37, 98);
            this.nomealuno.Name = "nomealuno";
            this.nomealuno.Size = new System.Drawing.Size(216, 29);
            this.nomealuno.TabIndex = 0;
            this.nomealuno.Text = "NOME DO ALUNO";
            // 
            // nota1
            // 
            this.nota1.AutoSize = true;
            this.nota1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nota1.Location = new System.Drawing.Point(37, 172);
            this.nota1.Name = "nota1";
            this.nota1.Size = new System.Drawing.Size(100, 29);
            this.nota1.TabIndex = 1;
            this.nota1.Text = "NOTA 1";
            // 
            // nota2
            // 
            this.nota2.AutoSize = true;
            this.nota2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nota2.Location = new System.Drawing.Point(37, 259);
            this.nota2.Name = "nota2";
            this.nota2.Size = new System.Drawing.Size(100, 29);
            this.nota2.TabIndex = 2;
            this.nota2.Text = "NOTA 2";
            // 
            // nota3
            // 
            this.nota3.AutoSize = true;
            this.nota3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nota3.Location = new System.Drawing.Point(37, 354);
            this.nota3.Name = "nota3";
            this.nota3.Size = new System.Drawing.Size(100, 29);
            this.nota3.TabIndex = 3;
            this.nota3.Text = "NOTA 3";
            // 
            // boxcalcular
            // 
            this.boxcalcular.Location = new System.Drawing.Point(548, 354);
            this.boxcalcular.Name = "boxcalcular";
            this.boxcalcular.Size = new System.Drawing.Size(129, 62);
            this.boxcalcular.TabIndex = 4;
            this.boxcalcular.Text = "CALCULAR";
            this.boxcalcular.UseVisualStyleBackColor = true;
            this.boxcalcular.Click += new System.EventHandler(this.boxcalcular_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(40, 134);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(285, 22);
            this.textBox1.TabIndex = 5;
            // 
            // boxnota1
            // 
            this.boxnota1.Location = new System.Drawing.Point(37, 218);
            this.boxnota1.Name = "boxnota1";
            this.boxnota1.Size = new System.Drawing.Size(288, 22);
            this.boxnota1.TabIndex = 6;
            // 
            // boxnota2
            // 
            this.boxnota2.Location = new System.Drawing.Point(37, 304);
            this.boxnota2.Name = "boxnota2";
            this.boxnota2.Size = new System.Drawing.Size(288, 22);
            this.boxnota2.TabIndex = 7;
            // 
            // boxnota3
            // 
            this.boxnota3.Location = new System.Drawing.Point(40, 394);
            this.boxnota3.Name = "boxnota3";
            this.boxnota3.Size = new System.Drawing.Size(285, 22);
            this.boxnota3.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(292, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(252, 29);
            this.label5.TabIndex = 9;
            this.label5.Text = "BOTETIM DO ALUNO";
            // 
            // situacaodoaluno
            // 
            this.situacaodoaluno.AutoSize = true;
            this.situacaodoaluno.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.situacaodoaluno.Location = new System.Drawing.Point(543, 98);
            this.situacaodoaluno.Name = "situacaodoaluno";
            this.situacaodoaluno.Size = new System.Drawing.Size(134, 29);
            this.situacaodoaluno.TabIndex = 10;
            this.situacaodoaluno.Text = "SITUAÇÃO";
            // 
            // resultado
            // 
            this.resultado.AutoSize = true;
            this.resultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultado.Location = new System.Drawing.Point(482, 224);
            this.resultado.Name = "resultado";
            this.resultado.Size = new System.Drawing.Size(0, 29);
            this.resultado.TabIndex = 11;
            // 
            // visualmedia
            // 
            this.visualmedia.AutoSize = true;
            this.visualmedia.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.visualmedia.Location = new System.Drawing.Point(662, 224);
            this.visualmedia.Name = "visualmedia";
            this.visualmedia.Size = new System.Drawing.Size(0, 29);
            this.visualmedia.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.visualmedia);
            this.Controls.Add(this.resultado);
            this.Controls.Add(this.situacaodoaluno);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.boxnota3);
            this.Controls.Add(this.boxnota2);
            this.Controls.Add(this.boxnota1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.boxcalcular);
            this.Controls.Add(this.nota3);
            this.Controls.Add(this.nota2);
            this.Controls.Add(this.nota1);
            this.Controls.Add(this.nomealuno);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nomealuno;
        private System.Windows.Forms.Label nota1;
        private System.Windows.Forms.Label nota2;
        private System.Windows.Forms.Label nota3;
        private System.Windows.Forms.Button boxcalcular;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox boxnota1;
        private System.Windows.Forms.TextBox boxnota2;
        private System.Windows.Forms.TextBox boxnota3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label situacaodoaluno;
        private System.Windows.Forms.Label resultado;
        private System.Windows.Forms.Label visualmedia;
    }
}

