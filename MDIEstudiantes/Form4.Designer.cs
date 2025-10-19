namespace MDIEstudiantes
{
    partial class Form4
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblTotalEstudiantes;
        private System.Windows.Forms.Label lblMejorPromedio;
        private System.Windows.Forms.Label lblPromedioGeneral;
        private System.Windows.Forms.GroupBox groupBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblTotalEstudiantes = new System.Windows.Forms.Label();
            this.lblMejorPromedio = new System.Windows.Forms.Label();
            this.lblPromedioGeneral = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // chart1
            // 
            this.chart1.BackColor = System.Drawing.Color.WhiteSmoke;
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(32, 45);
            this.chart1.Margin = new System.Windows.Forms.Padding(8);
            this.chart1.Name = "chart1";
            this.chart1.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Light;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Promedios";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(1600, 835);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            // 
            // btnActualizar
            // 
            this.btnActualizar.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnActualizar.Location = new System.Drawing.Point(1486, 930);
            this.btnActualizar.Margin = new System.Windows.Forms.Padding(8);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(200, 72);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblTotalEstudiantes
            // 
            this.lblTotalEstudiantes.AutoSize = true;
            this.lblTotalEstudiantes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEstudiantes.Location = new System.Drawing.Point(108, 953);
            this.lblTotalEstudiantes.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblTotalEstudiantes.Name = "lblTotalEstudiantes";
            this.lblTotalEstudiantes.Size = new System.Drawing.Size(267, 36);
            this.lblTotalEstudiantes.TabIndex = 2;
            this.lblTotalEstudiantes.Text = "Total estudiantes:";
            // 
            // lblMejorPromedio
            // 
            this.lblMejorPromedio.AutoSize = true;
            this.lblMejorPromedio.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMejorPromedio.Location = new System.Drawing.Point(544, 953);
            this.lblMejorPromedio.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblMejorPromedio.Name = "lblMejorPromedio";
            this.lblMejorPromedio.Size = new System.Drawing.Size(245, 36);
            this.lblMejorPromedio.TabIndex = 3;
            this.lblMejorPromedio.Text = "Mejor promedio:";
            // 
            // lblPromedioGeneral
            // 
            this.lblPromedioGeneral.AutoSize = true;
            this.lblPromedioGeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPromedioGeneral.Location = new System.Drawing.Point(984, 953);
            this.lblPromedioGeneral.Margin = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblPromedioGeneral.Name = "lblPromedioGeneral";
            this.lblPromedioGeneral.Size = new System.Drawing.Size(274, 36);
            this.lblPromedioGeneral.TabIndex = 4;
            this.lblPromedioGeneral.Text = "Promedio general:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chart1);
            this.groupBox1.Location = new System.Drawing.Point(54, 48);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(8);
            this.groupBox1.Size = new System.Drawing.Size(1706, 866);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Gráfico de Mejores Promedios";
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(1857, 1083);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblPromedioGeneral);
            this.Controls.Add(this.lblMejorPromedio);
            this.Controls.Add(this.lblTotalEstudiantes);
            this.Controls.Add(this.btnActualizar);
            this.Margin = new System.Windows.Forms.Padding(8);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gráfico de Promedios";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}