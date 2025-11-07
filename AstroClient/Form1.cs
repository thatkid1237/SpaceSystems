// ==========================================================
// Project: AstroClient
// File: Form1.cs
// Author: Alexander Thomas
// Date: 07/11/2025
// Description:
//   WinForms client that connects to AstroServer via WCF
//   Named Pipe. Written for C# 7.3 compatibility.
// ==========================================================

// ==========================================================
// Project: AstroClient
// File: Form1.cs
// Author: Alexander Thomas
// Date: 07/11/2025
// Description:
//   WinForms client that connects to AstroServer via WCF
//   Named Pipe and performs astronomical calculations.
//   Compatible with C# 7.3 / .NET Framework 4.8
// ==========================================================
// ==========================================================
// Project: AstroClient
// File: Form1.cs
// Author: Alexander Thomas
// Date: 07/11/2025
// Description:
//   WinForms client that connects to AstroServer via WCF Named Pipe.
//   Includes language pack support for English, French, and German.
// ==========================================================

using AstroClient.Properties;
using System;
using System.Globalization;
using System.ServiceModel;
using System.Threading;
using System.Windows.Forms;
//using System.Resources;
//using AstroClient.Properties;  // gives access to Resources.resx

namespace AstroClient
{
    public partial class Form1 : Form
    {
        private readonly IAstroContract proxy;
        // private ResourceManager rm;

        public Form1()
        {
            InitializeComponent();

            // Connect to WCF service
            var factory = new ChannelFactory<IAstroContract>(
                new NetNamedPipeBinding(),
                new EndpointAddress("net.pipe://localhost/AstroService/PipeAstro"));

            proxy = factory.CreateChannel();

            // Setup resource manager
            //rm = new ResourceManager("AstroClient.Resources", Assembly.GetExecutingAssembly());
            ApplyLanguage("en"); // default language
        }

        // ==========================================================
        // CALCULATION BUTTONS
        // ==========================================================

        private void btnVelocity_Click(object sender, EventArgs e)
        {
            try
            {
                double obs = double.Parse(txtObs.Text);
                double rest = double.Parse(txtRest.Text);
                txtVel.Text = proxy.StarVelocity(obs, rest).ToString("E3", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Velocity Error: " + ex.Message);
            }
        }

        private void btnDistance_Click(object sender, EventArgs e)
        {
            try
            {
                double arc = double.Parse(txtArc.Text);
                txtDist.Text = proxy.StarDistance(arc).ToString("F3");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Distance Error: " + ex.Message);
            }
        }

        private void btnKelvin_Click(object sender, EventArgs e)
        {
            try
            {
                double c = double.Parse(txtC.Text);
                txtKel.Text = proxy.ToKelvin(c).ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Temperature Error: " + ex.Message);
            }
        }

        private void btnHorizon_Click(object sender, EventArgs e)
        {
            try
            {
                double m = double.Parse(txtMass.Text);
                txtHoriz.Text = proxy.EventHorizon(m).ToString("E3", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Horizon Error: " + ex.Message);
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            try
            {
                double obs = double.Parse(txtObs.Text);
                double rest = double.Parse(txtRest.Text);
                txtVel.Text = proxy.StarVelocity(obs, rest).ToString("E3", CultureInfo.InvariantCulture);

                double arc = double.Parse(txtArc.Text);
                txtDist.Text = proxy.StarDistance(arc).ToString("F3");

                double c = double.Parse(txtC.Text);
                txtKel.Text = proxy.ToKelvin(c).ToString("F2");

                double m = double.Parse(txtMass.Text);
                txtHoriz.Text = proxy.EventHorizon(m).ToString("E3", CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during calculation: " + ex.Message);
            }
        }

        // ==========================================================
        // THEME HANDLERS
        // ==========================================================

        private void dayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetTheme(System.Drawing.Color.White, System.Drawing.Color.Black);
        }

        private void nightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetTheme(System.Drawing.Color.Black, System.Drawing.Color.LightGray);
        }

        private void customColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog dlg = new ColorDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    BackColor = dlg.Color;
            }
        }

        private void customFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FontDialog dlg = new FontDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                    Font = dlg.Font;
            }
        }

        private void SetTheme(System.Drawing.Color bg, System.Drawing.Color fg)
        {
            BackColor = bg;
            ForeColor = fg;

            foreach (Control c in Controls)
            {
                c.BackColor = bg;
                c.ForeColor = fg;
            }
        }

        // ==========================================================
        // LANGUAGE MENU HANDLERS
        // ==========================================================

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyLanguage("en");
        }

        private void frenchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyLanguage("fr");
        }

        private void germanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyLanguage("de");
        }

        // ==========================================================
        // APPLY LANGUAGE (Loads .resx content dynamically)
        // ==========================================================

        private void ApplyLanguage(string code)
        {
            try
            {
                // Tell the auto-generated Resources class which culture to use
                CultureInfo ci = new CultureInfo(code);
                Resources.Culture = ci;

                // Form & group titles
                this.Text = Resources.FormTitle;
                groupBoxInput.Text = Resources.InputGroup;
                groupBoxResults.Text = Resources.ResultGroup;

                // Input labels
                lblObs.Text = Resources.Observed;
                lblRest.Text = Resources.Rest;
                lblArc.Text = Resources.Parallax;
                lblTemp.Text = Resources.Temp;
                lblMass.Text = Resources.Mass;

                // Result labels
                lblVel.Text = Resources.VelResult;
                lblDist.Text = Resources.DistResult;
                lblKel.Text = Resources.KelResult;
                lblHoriz.Text = Resources.HorResult;

                // Buttons
                btnVelocity.Text = Resources.Velocity;
                btnDistance.Text = Resources.Distance;
                btnKelvin.Text = Resources.Kelvin;
                btnHorizon.Text = Resources.Horizon;
                btnAll.Text = Resources.All;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Language load error: " + ex.Message);
            }
        }
    }
}
