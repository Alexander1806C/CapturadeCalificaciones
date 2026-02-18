namespace CapturadeCalificaciones
{
    partial class Form1
    {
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
            dgvDatos = new DataGridView();
            btnSecuencial = new Button();
            btnIndexado = new Button();
            btnMover = new Button();
            btnBuscar = new Button();
            btnPropiedades = new Button();
            btnCopiar = new Button();
            btnEliminar = new Button();
            btnDirecto = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(12, 12);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Size = new Size(402, 241);
            dgvDatos.TabIndex = 0;
            // 
            // btnSecuencial
            // 
            btnSecuencial.Location = new Point(472, 12);
            btnSecuencial.Name = "btnSecuencial";
            btnSecuencial.Size = new Size(87, 23);
            btnSecuencial.TabIndex = 1;
            btnSecuencial.Text = "Secuencial";
            btnSecuencial.UseVisualStyleBackColor = true;
            btnSecuencial.Click += btnSecuencial_Click;
            // 
            // btnIndexado
            // 
            btnIndexado.Location = new Point(472, 73);
            btnIndexado.Name = "btnIndexado";
            btnIndexado.Size = new Size(87, 23);
            btnIndexado.TabIndex = 2;
            btnIndexado.Text = "Indexado";
            btnIndexado.UseVisualStyleBackColor = true;
            btnIndexado.Click += btnIndexado_Click;
            // 
            // btnMover
            // 
            btnMover.Location = new Point(237, 272);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(75, 23);
            btnMover.TabIndex = 3;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(136, 272);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnPropiedades
            // 
            btnPropiedades.Location = new Point(332, 272);
            btnPropiedades.Name = "btnPropiedades";
            btnPropiedades.Size = new Size(94, 23);
            btnPropiedades.TabIndex = 5;
            btnPropiedades.Text = "Propiedades";
            btnPropiedades.UseVisualStyleBackColor = true;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(32, 272);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(75, 23);
            btnCopiar.TabIndex = 6;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(459, 272);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 7;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnDirecto
            // 
            btnDirecto.Location = new Point(472, 132);
            btnDirecto.Name = "btnDirecto";
            btnDirecto.Size = new Size(87, 23);
            btnDirecto.TabIndex = 8;
            btnDirecto.Text = "Directo";
            btnDirecto.UseVisualStyleBackColor = true;
            btnDirecto.Click += btnDirecto_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDirecto);
            Controls.Add(btnEliminar);
            Controls.Add(btnCopiar);
            Controls.Add(btnPropiedades);
            Controls.Add(btnBuscar);
            Controls.Add(btnMover);
            Controls.Add(btnIndexado);
            Controls.Add(btnSecuencial);
            Controls.Add(dgvDatos);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDatos;
        private Button btnSecuencial;
        private Button btnIndexado;
        private Button btnMover;
        private Button btnBuscar;
        private Button btnPropiedades;
        private Button btnCopiar;
        private Button btnEliminar;
        private Button btnDirecto;
    }
}
