namespace Busqueda_Ordenamiento.Formularios
{
    partial class Frmselectionsort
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbNumBusc = new System.Windows.Forms.TextBox();
            this.btnJumpSearch = new System.Windows.Forms.Button();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.tbCantidad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbOrdenada = new System.Windows.Forms.ListBox();
            this.lbDurationSorted = new System.Windows.Forms.Label();
            this.lbDuration = new System.Windows.Forms.Label();
            this.lbTimeEndSorted = new System.Windows.Forms.Label();
            this.lblTiempoFINAL = new System.Windows.Forms.Label();
            this.lbTimeIniSorted = new System.Windows.Forms.Label();
            this.lblTiempoINIT = new System.Windows.Forms.Label();
            this.lbOrdenar = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.tbNumBusc);
            this.groupBox1.Controls.Add(this.btnJumpSearch);
            this.groupBox1.Controls.Add(this.btnOrdenar);
            this.groupBox1.Controls.Add(this.btnGenerar);
            this.groupBox1.Controls.Add(this.tbCantidad);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(97, 15);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(476, 273);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Datos";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(64, 171);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 22);
            this.label3.TabIndex = 7;
            this.label3.Text = "Valor a buscar:";
            // 
            // tbNumBusc
            // 
            this.tbNumBusc.BackColor = System.Drawing.Color.White;
            this.tbNumBusc.Location = new System.Drawing.Point(204, 167);
            this.tbNumBusc.Margin = new System.Windows.Forms.Padding(4);
            this.tbNumBusc.Name = "tbNumBusc";
            this.tbNumBusc.Size = new System.Drawing.Size(137, 30);
            this.tbNumBusc.TabIndex = 6;
            this.tbNumBusc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnJumpSearch
            // 
            this.btnJumpSearch.Location = new System.Drawing.Point(123, 207);
            this.btnJumpSearch.Margin = new System.Windows.Forms.Padding(4);
            this.btnJumpSearch.Name = "btnJumpSearch";
            this.btnJumpSearch.Size = new System.Drawing.Size(175, 39);
            this.btnJumpSearch.TabIndex = 5;
            this.btnJumpSearch.Text = "Búsqueda Jump Search";
            this.btnJumpSearch.UseVisualStyleBackColor = true;
            this.btnJumpSearch.Click += new System.EventHandler(this.btnJumpSearch_Click);
            // 
            // btnOrdenar
            // 
            this.btnOrdenar.Location = new System.Drawing.Point(252, 126);
            this.btnOrdenar.Margin = new System.Windows.Forms.Padding(4);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.Size = new System.Drawing.Size(109, 34);
            this.btnOrdenar.TabIndex = 3;
            this.btnOrdenar.Text = "Ordenar";
            this.btnOrdenar.UseVisualStyleBackColor = true;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);
            // 
            // btnGenerar
            // 
            this.btnGenerar.Location = new System.Drawing.Point(69, 126);
            this.btnGenerar.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(175, 34);
            this.btnGenerar.TabIndex = 2;
            this.btnGenerar.Text = "Generar Números";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // tbCantidad
            // 
            this.tbCantidad.BackColor = System.Drawing.Color.White;
            this.tbCantidad.Location = new System.Drawing.Point(267, 21);
            this.tbCantidad.Margin = new System.Windows.Forms.Padding(4);
            this.tbCantidad.Name = "tbCantidad";
            this.tbCantidad.Size = new System.Drawing.Size(173, 30);
            this.tbCantidad.TabIndex = 1;
            this.tbCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(64, 25);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cantidad de Registros:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbOrdenada);
            this.groupBox2.Controls.Add(this.lbDurationSorted);
            this.groupBox2.Controls.Add(this.lbDuration);
            this.groupBox2.Controls.Add(this.lbTimeEndSorted);
            this.groupBox2.Controls.Add(this.lblTiempoFINAL);
            this.groupBox2.Controls.Add(this.lbTimeIniSorted);
            this.groupBox2.Controls.Add(this.lblTiempoINIT);
            this.groupBox2.Controls.Add(this.lbOrdenar);
            this.groupBox2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(97, 295);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(476, 498);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Registros:";
            // 
            // lbOrdenada
            // 
            this.lbOrdenada.BackColor = System.Drawing.Color.White;
            this.lbOrdenada.FormattingEnabled = true;
            this.lbOrdenada.ItemHeight = 22;
            this.lbOrdenada.Location = new System.Drawing.Point(25, 266);
            this.lbOrdenada.Margin = new System.Windows.Forms.Padding(4);
            this.lbOrdenada.Name = "lbOrdenada";
            this.lbOrdenada.Size = new System.Drawing.Size(159, 202);
            this.lbOrdenada.TabIndex = 8;
            // 
            // lbDurationSorted
            // 
            this.lbDurationSorted.AutoSize = true;
            this.lbDurationSorted.Location = new System.Drawing.Point(225, 396);
            this.lbDurationSorted.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDurationSorted.Name = "lbDurationSorted";
            this.lbDurationSorted.Size = new System.Drawing.Size(184, 22);
            this.lbDurationSorted.TabIndex = 7;
            this.lbDurationSorted.Text = "Duración: 0 Segundos";
            // 
            // lbDuration
            // 
            this.lbDuration.AutoSize = true;
            this.lbDuration.Location = new System.Drawing.Point(225, 162);
            this.lbDuration.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDuration.Name = "lbDuration";
            this.lbDuration.Size = new System.Drawing.Size(184, 22);
            this.lbDuration.TabIndex = 6;
            this.lbDuration.Text = "Duración: 0 Segundos";
            // 
            // lbTimeEndSorted
            // 
            this.lbTimeEndSorted.AutoSize = true;
            this.lbTimeEndSorted.Location = new System.Drawing.Point(225, 354);
            this.lbTimeEndSorted.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTimeEndSorted.Name = "lbTimeEndSorted";
            this.lbTimeEndSorted.Size = new System.Drawing.Size(203, 22);
            this.lbTimeEndSorted.TabIndex = 5;
            this.lbTimeEndSorted.Text = "Tiempo de fin: 00:00:00";
            // 
            // lblTiempoFINAL
            // 
            this.lblTiempoFINAL.AutoSize = true;
            this.lblTiempoFINAL.Location = new System.Drawing.Point(225, 121);
            this.lblTiempoFINAL.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTiempoFINAL.Name = "lblTiempoFINAL";
            this.lblTiempoFINAL.Size = new System.Drawing.Size(203, 22);
            this.lblTiempoFINAL.TabIndex = 4;
            this.lblTiempoFINAL.Text = "Tiempo de fin: 00:00:00";
            // 
            // lbTimeIniSorted
            // 
            this.lbTimeIniSorted.AutoSize = true;
            this.lbTimeIniSorted.Location = new System.Drawing.Point(225, 316);
            this.lbTimeIniSorted.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTimeIniSorted.Name = "lbTimeIniSorted";
            this.lbTimeIniSorted.Size = new System.Drawing.Size(228, 22);
            this.lbTimeIniSorted.TabIndex = 3;
            this.lbTimeIniSorted.Text = "Tiempo de inicio: 00:00:00";
            // 
            // lblTiempoINIT
            // 
            this.lblTiempoINIT.AutoSize = true;
            this.lblTiempoINIT.Location = new System.Drawing.Point(225, 82);
            this.lblTiempoINIT.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTiempoINIT.Name = "lblTiempoINIT";
            this.lblTiempoINIT.Size = new System.Drawing.Size(228, 22);
            this.lblTiempoINIT.TabIndex = 2;
            this.lblTiempoINIT.Text = "Tiempo de inicio: 00:00:00";
            this.lblTiempoINIT.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTiempoINIT.Click += new System.EventHandler(this.lblTiempoINIT_Click);
            // 
            // lbOrdenar
            // 
            this.lbOrdenar.BackColor = System.Drawing.Color.White;
            this.lbOrdenar.FormattingEnabled = true;
            this.lbOrdenar.ItemHeight = 22;
            this.lbOrdenar.Location = new System.Drawing.Point(25, 32);
            this.lbOrdenar.Margin = new System.Windows.Forms.Padding(4);
            this.lbOrdenar.Name = "lbOrdenar";
            this.lbOrdenar.Size = new System.Drawing.Size(159, 202);
            this.lbOrdenar.TabIndex = 0;
            // 
            // Frmselectionsort
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1077, 809);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Frmselectionsort";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ordenamiento de seleccion";
            this.Load += new System.EventHandler(this.Frmselectionsort_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.TextBox tbCantidad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnJumpSearch;
    
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lbOrdenar;
        private System.Windows.Forms.Label lbDurationSorted;
        private System.Windows.Forms.Label lbDuration;
        private System.Windows.Forms.Label lbTimeEndSorted;
        private System.Windows.Forms.Label lblTiempoFINAL;
        private System.Windows.Forms.Label lbTimeIniSorted;
        private System.Windows.Forms.Label lblTiempoINIT;
        private System.Windows.Forms.ListBox lbOrdenada;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbNumBusc;
    }
}