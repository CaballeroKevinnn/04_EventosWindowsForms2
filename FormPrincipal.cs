using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventosWindowsForms2
{
    public partial class FormPrincipal : Form
    {
        
        private System.Windows.Forms.Timer miTimer;
        private int contadorSegundos = 0;

        
        public FormPrincipal()
        {
            InitializeComponent();
            ConfigurarEventos();
        }

        
        private void ConfigurarEventos()
        {
           
            lblEstado.Click += (sender, e) =>
            {
               
                if (lblEstado.Text.Contains("Inactivo"))
                {
                    lblEstado.Text = "Estado: Activo";
                    lblEstado.ForeColor = Color.Green;
                }
                else
                {
                    lblEstado.Text = "Estado: Inactivo";
                    lblEstado.ForeColor = Color.Red;
                }
            };

           
            txtSoloDigitos.KeyPress += ValidarSoloDigitos;

            
            txtSoloDigitos.TextChanged += (sender, e) =>
            {
                
                txtSoloDigitos.BackColor = string.IsNullOrEmpty(txtSoloDigitos.Text)
                    ? Color.White
                    : Color.LightYellow;
            };

            pnlDragDrop.DragEnter += (sender, e) =>
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                {
                    e.Effect = DragDropEffects.Copy;
                    pnlDragDrop.BackColor = Color.LightBlue;
                }
            };
            pnlDragDrop.DragLeave += (sender, e) =>
            {
                pnlDragDrop.BackColor = Color.LightGray;
            };

            pnlDragDrop.DragDrop += ManejarDragDrop;

            btnIniciarTimer.Click += (sender, e) =>
            {
               
                if (miTimer == null)
                {
                    miTimer = new System.Windows.Forms.Timer();
                    miTimer.Interval = 1000; 

                   
                    miTimer.Tick += (s, args) =>
                    {
                        contadorSegundos++;
                        lblContador.Text = $"Tiempo: {contadorSegundos}s";
                    };
                }

                if (miTimer.Enabled)
                {
                    miTimer.Stop();
                    btnIniciarTimer.Text = "Iniciar Timer";
                    btnIniciarTimer.BackColor = SystemColors.Control;
                }
                else
                {
                    miTimer.Start();
                    btnIniciarTimer.Text = "Detener Timer";
                    btnIniciarTimer.BackColor = Color.LightCoral;
                }
            };
        }

        private void ValidarSoloDigitos(object sender, KeyPressEventArgs e)
        {
            
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; 
                System.Media.SystemSounds.Beep.Play(); 
            }
        }

        private void ManejarDragDrop(object sender, DragEventArgs e)
        {
            pnlDragDrop.BackColor = Color.LightGray;

            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);

            if (archivos != null && archivos.Length > 0)
            {
                string archivo = archivos[0];

                string ext = System.IO.Path.GetExtension(archivo).ToLower();
                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" ||
                    ext == ".bmp" || ext == ".gif")
                {
                    try
                    {
                        Image imagen = Image.FromFile(archivo);
                        pnlDragDrop.BackgroundImage = imagen;
                        pnlDragDrop.BackgroundImageLayout = ImageLayout.Zoom;

                        foreach (Control ctrl in pnlDragDrop.Controls)
                        {
                            if (ctrl is Label)
                            {
                                ctrl.Visible = false;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cargar imagen: {ex.Message}",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, arrastra un archivo de imagen válido\n" +
                        "Formatos soportados: JPG, PNG, BMP, GIF",
                        "Formato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}

