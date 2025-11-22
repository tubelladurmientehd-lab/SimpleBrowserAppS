using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleBrowserApp
{
    public class Form1 : Form
    {
        private Panel headerPanel;
        private TextBox txtUrl;
        private Button btnGo;
        private WebBrowser wb;

        public Form1()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            // 1. Configuración de la Ventana (Estilo Dark)
            Text = "Navegador Simple";
            Size = new Size(1000, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(32, 32, 32); // Gris Oscuro

            // 2. Panel Superior (Barra de herramientas)
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(45, 45, 48) // Un poco más claro que el fondo
            };

            // 3. Botón "Ir"
            btnGo = new Button
            {
                Text = "IR",
                Width = 80,
                Height = 35,
                Dock = DockStyle.Right, // Pegado a la derecha
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            // Margen para que no quede pegado al borde
            btnGo.FlatAppearance.BorderSize = 0;
            btnGo.Click += (s, e) => Navigate();

            // 4. Barra de Direcciones
            txtUrl = new TextBox
            {
                Height = 35, // Altura visual
                Font = new Font("Segoe UI", 12),
                Anchor = AnchorStyles.Left | AnchorStyles.Right, // Se estira si agrandas la ventana
                Location = new Point(10, 12), // Posición manual dentro del panel
                Width = 880 // Ancho inicial (se ajustará solo)
            };
            // Permitir pulsar ENTER para buscar
            txtUrl.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Navigate(); };

            // 5. El Navegador Web
            wb = new WebBrowser
            {
                Dock = DockStyle.Fill, // Ocupa todo el espacio restante
                ScriptErrorsSuppressed = true // EVITA ERRORES MOLESTOS DE JAVASCRIPT
            };

            // Ensamblaje
            headerPanel.Controls.Add(btnGo);
            headerPanel.Controls.Add(txtUrl);

            Controls.Add(wb);          // Primero el navegador (llenará el fondo)
            Controls.Add(headerPanel); // Luego el panel (quedará arriba)
        }

        private void Navigate()
        {
            var url = txtUrl.Text.Trim();
            if (string.IsNullOrEmpty(url)) return;

            // Corrección automática de protocolo
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url; // Preferir HTTPS hoy en día
            }

            try
            {
                wb.Navigate(url);
            }
            catch
            {
                MessageBox.Show("Error de navegación.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
