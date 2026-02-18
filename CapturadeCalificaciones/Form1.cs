namespace CapturadeCalificaciones
{
    public partial class Form1 : Form
    {
        const int TAM_NOMBRE = 20;
        const int TAM_REGISTRO = 4 + 40 + 8;
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
           // ConfigurarGrid(dgvCaptura);
            ConfigurarGrid(dgvDatos);
            
        }
        private void ConfigurarGrid(DataGridView dgv)
        {
            dgv.Columns.Clear();
            dgv.Columns.Add("ID", "ID");
            dgv.Columns.Add("Nombre", "Nombre");
            dgv.Columns.Add("Calificacion", "Calificación");
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

     
        private void CrearSecuencial()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo TXT (*.txt)|*.txt";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                List<string> lineas = new List<string>();

                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        lineas.Add(
                            row.Cells[0].Value + "," +
                            row.Cells[1].Value + "," +
                            row.Cells[2].Value
                        );
                    }
                }

                File.WriteAllLines(sfd.FileName, lineas);
                MessageBox.Show("Archivo Secuencial creado.");
            }
        }

       
        private void CrearIndexado()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo CSV (*.csv)|*.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                HashSet<string> ids = new HashSet<string>();
                List<string> lineas = new List<string>();

                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string id = row.Cells[0].Value?.ToString();

                        if (ids.Contains(id))
                        {
                            MessageBox.Show("ID repetido no permitido.");
                            return;
                        }

                        ids.Add(id);

                        lineas.Add(
                            id + "," +
                            row.Cells[1].Value + "," +
                            row.Cells[2].Value
                        );
                    }
                }

                File.WriteAllLines(sfd.FileName, lineas);
                MessageBox.Show("Archivo Indexado creado.");
            }
        }

      
        private void CrearDirecto()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo DAT (*.dat)|*.dat";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                foreach (DataGridViewRow row in dgvDatos.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        int id = Convert.ToInt32(row.Cells[0].Value);
                        string nombre = row.Cells[1].Value.ToString();
                        double cal = Convert.ToDouble(row.Cells[2].Value);

                        using (FileStream fs = new FileStream(sfd.FileName, FileMode.OpenOrCreate))
                        using (BinaryWriter bw = new BinaryWriter(fs))
                        {
                            long pos = (id - 1) * TAM_REGISTRO;
                            fs.Seek(pos, SeekOrigin.Begin);

                            bw.Write(id);
                            bw.Write(nombre.PadRight(TAM_NOMBRE).ToCharArray());
                            bw.Write(cal);
                        }
                    }
                }

                MessageBox.Show("Archivo Directo creado.");
            }
        }

       
        private void Buscar()
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string idBuscado = Microsoft.VisualBasic.Interaction.InputBox("Ingrese ID");

                if (ofd.FileName.EndsWith(".dat"))
                {
                    using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open))
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        int id = int.Parse(idBuscado);
                        long pos = (id - 1) * TAM_REGISTRO;

                        if (pos >= fs.Length)
                        {
                            MessageBox.Show("No existe.");
                            return;
                        }

                        fs.Seek(pos, SeekOrigin.Begin);

                        int idLeido = br.ReadInt32();
                        string nombre = new string(br.ReadChars(TAM_NOMBRE)).Trim();
                        double cal = br.ReadDouble();

                        MessageBox.Show("Alumno: " + nombre + "\nCalificación: " + cal);
                    }
                }
                else
                {
                    string[] lineas = File.ReadAllLines(ofd.FileName);

                    foreach (string l in lineas)
                    {
                        string[] p = l.Split(',');

                        if (p[0] == idBuscado)
                        {
                            MessageBox.Show("Alumno: " + p[1] +
                                            "\nCalificación: " + p[2]);
                            return;
                        }
                    }

                    MessageBox.Show("No encontrado.");
                }
            }
        }

      
        private void EliminarArchivo()
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                File.Delete(ofd.FileName);
                MessageBox.Show("Archivo eliminado.");
            }
        }

     
        private void CopiarArchivo()
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FolderBrowserDialog fbd = new FolderBrowserDialog();

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string destino = Path.Combine(fbd.SelectedPath,
                        Path.GetFileName(ofd.FileName));

                    File.Copy(ofd.FileName, destino, true);
                    MessageBox.Show("Archivo copiado.");
                }
            }
        }

   
        private void MoverArchivo()
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FolderBrowserDialog fbd = new FolderBrowserDialog();

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string destino = Path.Combine(fbd.SelectedPath,
                        Path.GetFileName(ofd.FileName));

                    File.Move(ofd.FileName, destino);
                    MessageBox.Show("Archivo movido.");
                }
            }
        }

        
        private void VerPropiedades()
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                FileInfo info = new FileInfo(ofd.FileName);

                MessageBox.Show(
                    "Nombre: " + info.Name +
                    "\nTamaño: " + info.Length +
                    "\nExtensión: " + info.Extension +
                    "\nCreación: " + info.CreationTime +
                    "\nModificación: " + info.LastWriteTime
                );
            }
        }

        private void CrearArchivoDesdeCaptura()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "Crear Nuevo Archivo";
            sfd.Filter = "Archivo TXT (*.txt)|*.txt|Archivo CSV (*.csv)|*.csv|Archivo DAT (*.dat)|*.dat";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string extension = Path.GetExtension(sfd.FileName).ToLower();

                if (extension == ".txt" || extension == ".csv")
                {
                    List<string> lineas = new List<string>();

                    foreach (DataGridViewRow row in dgvDatos.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            lineas.Add(
                                row.Cells[0].Value + "," +
                                row.Cells[1].Value + "," +
                                row.Cells[2].Value
                            );
                        }
                    }

                    File.WriteAllLines(sfd.FileName, lineas);
                }
                else if (extension == ".dat")
                {
                    using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                    using (BinaryWriter bw = new BinaryWriter(fs))
                    {
                        foreach (DataGridViewRow row in dgvDatos.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                int id = Convert.ToInt32(row.Cells[0].Value);
                                string nombre = row.Cells[1].Value.ToString();
                                double cal = Convert.ToDouble(row.Cells[2].Value);

                                long pos = (id - 1) * TAM_REGISTRO;
                                fs.Seek(pos, SeekOrigin.Begin);

                                bw.Write(id);
                                bw.Write(nombre.PadRight(TAM_NOMBRE).ToCharArray());
                                bw.Write(cal);
                            }
                        }
                    }
                }

                MessageBox.Show("Archivo creado con datos correctamente.");

                dgvDatos.Rows.Clear();
            }
        }



       

        private void btnSecuencial_Click(object sender, EventArgs e)
        {
            CrearSecuencial();
        }

        private void btnIndexado_Click(object sender, EventArgs e)
        {
            CrearIndexado();
        }

        private void btnDirecto_Click(object sender, EventArgs e)
        {
            CrearDirecto();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarArchivo();
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            CopiarArchivo();
        }

        private void btnMover_Click(object sender, EventArgs e)
        {
            MoverArchivo();
        }

        private void btnPropiedades_Click(object sender, EventArgs e)
        {
            VerPropiedades();
        }
       

    }
}
