// ==========================================================
// Project: AstroClient
// File: Form1.Designer.cs
// Author: Alexander Thomas
// Date: 07/11/2025
// Description:
//   Defines the layout for the AstroClient user interface.
//   Includes input fields, results, and control buttons.
// ==========================================================

namespace AstroClient
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // UI Components
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem languageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem frenchToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem germanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem themeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dayToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nightToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customColorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem customFontToolStripMenuItem;

        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.GroupBox groupBoxResults;

        private System.Windows.Forms.Label lblObs;
        private System.Windows.Forms.Label lblRest;
        private System.Windows.Forms.Label lblArc;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label lblMass;

        private System.Windows.Forms.TextBox txtObs;
        private System.Windows.Forms.TextBox txtRest;
        private System.Windows.Forms.TextBox txtArc;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.TextBox txtMass;

        private System.Windows.Forms.Button btnVelocity;
        private System.Windows.Forms.Button btnDistance;
        private System.Windows.Forms.Button btnKelvin;
        private System.Windows.Forms.Button btnHorizon;
        private System.Windows.Forms.Button btnAll;

        private System.Windows.Forms.Label lblVel;
        private System.Windows.Forms.Label lblDist;
        private System.Windows.Forms.Label lblKel;
        private System.Windows.Forms.Label lblHoriz;

        private System.Windows.Forms.TextBox txtVel;
        private System.Windows.Forms.TextBox txtDist;
        private System.Windows.Forms.TextBox txtKel;
        private System.Windows.Forms.TextBox txtHoriz;

        /// <summary>
        /// Clean up resources
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ------------------- MENU STRIP -------------------
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.languageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.frenchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.germanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.themeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dayToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.customFontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();

            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.languageToolStripMenuItem, this.themeToolStripMenuItem});
            this.languageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.englishToolStripMenuItem, this.frenchToolStripMenuItem, this.germanToolStripMenuItem});
            this.themeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.dayToolStripMenuItem, this.nightToolStripMenuItem,
                this.customColorToolStripMenuItem, this.customFontToolStripMenuItem});

            this.languageToolStripMenuItem.Text = "Language";
            this.englishToolStripMenuItem.Text = "English";
            this.frenchToolStripMenuItem.Text = "French";
            this.germanToolStripMenuItem.Text = "German";
            this.themeToolStripMenuItem.Text = "Theme";
            this.dayToolStripMenuItem.Text = "Day";
            this.nightToolStripMenuItem.Text = "Night";
            this.customColorToolStripMenuItem.Text = "Custom Color";
            this.customFontToolStripMenuItem.Text = "Custom Font";

            // Assign click events
            this.englishToolStripMenuItem.Click += new System.EventHandler(this.englishToolStripMenuItem_Click);
            this.frenchToolStripMenuItem.Click += new System.EventHandler(this.frenchToolStripMenuItem_Click);
            this.germanToolStripMenuItem.Click += new System.EventHandler(this.germanToolStripMenuItem_Click);
            this.dayToolStripMenuItem.Click += new System.EventHandler(this.dayToolStripMenuItem_Click);
            this.nightToolStripMenuItem.Click += new System.EventHandler(this.nightToolStripMenuItem_Click);
            this.customColorToolStripMenuItem.Click += new System.EventHandler(this.customColorToolStripMenuItem_Click);
            this.customFontToolStripMenuItem.Click += new System.EventHandler(this.customFontToolStripMenuItem_Click);

            // ------------------- INPUT GROUPBOX -------------------
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.groupBoxInput.Text = "Input Data";
            this.groupBoxInput.Location = new System.Drawing.Point(20, 50);
            this.groupBoxInput.Size = new System.Drawing.Size(400, 400);

            // Input Labels
            this.lblObs = new System.Windows.Forms.Label();
            this.lblRest = new System.Windows.Forms.Label();
            this.lblArc = new System.Windows.Forms.Label();
            this.lblTemp = new System.Windows.Forms.Label();
            this.lblMass = new System.Windows.Forms.Label();

            this.lblObs.Text = "Observed Wavelength (m):";
            this.lblRest.Text = "Rest Wavelength (m):";
            this.lblArc.Text = "Parallax Angle (arcsec):";
            this.lblTemp.Text = "Temperature (°C):";
            this.lblMass.Text = "Star Mass (kg):";

            System.Windows.Forms.Label[] inputLabels = { lblObs, lblRest, lblArc, lblTemp, lblMass };
            for (int i = 0; i < inputLabels.Length; i++)
            {
                inputLabels[i].AutoSize = true;
                inputLabels[i].Location = new System.Drawing.Point(20, 40 + (i * 60));
                this.groupBoxInput.Controls.Add(inputLabels[i]);
            }

            // Input TextBoxes
            this.txtObs = new System.Windows.Forms.TextBox();
            this.txtRest = new System.Windows.Forms.TextBox();
            this.txtArc = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.txtMass = new System.Windows.Forms.TextBox();

            System.Windows.Forms.TextBox[] inputBoxes = { txtObs, txtRest, txtArc, txtC, txtMass };
            for (int i = 0; i < inputBoxes.Length; i++)
            {
                inputBoxes[i].Location = new System.Drawing.Point(220, 37 + (i * 60));
                inputBoxes[i].Width = 150;
                this.groupBoxInput.Controls.Add(inputBoxes[i]);
            }

            // ------------------- RESULTS GROUPBOX -------------------
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.groupBoxResults.Text = "Calculated Results";
            this.groupBoxResults.Location = new System.Drawing.Point(430, 50);
            this.groupBoxResults.Size = new System.Drawing.Size(430, 400);

            this.lblVel = new System.Windows.Forms.Label();
            this.lblDist = new System.Windows.Forms.Label();
            this.lblKel = new System.Windows.Forms.Label();
            this.lblHoriz = new System.Windows.Forms.Label();

            this.lblVel.Text = "Velocity (m/s):";
            this.lblDist.Text = "Distance (parsecs):";
            this.lblKel.Text = "Temperature (K):";
            this.lblHoriz.Text = "Event Horizon (m):";

            System.Windows.Forms.Label[] resultLabels = { lblVel, lblDist, lblKel, lblHoriz };
            for (int i = 0; i < resultLabels.Length; i++)
            {
                resultLabels[i].AutoSize = true;
                resultLabels[i].Location = new System.Drawing.Point(20, 40 + (i * 60));
                this.groupBoxResults.Controls.Add(resultLabels[i]);
            }

            this.txtVel = new System.Windows.Forms.TextBox();
            this.txtDist = new System.Windows.Forms.TextBox();
            this.txtKel = new System.Windows.Forms.TextBox();
            this.txtHoriz = new System.Windows.Forms.TextBox();

            System.Windows.Forms.TextBox[] resultBoxes = { txtVel, txtDist, txtKel, txtHoriz };
            for (int i = 0; i < resultBoxes.Length; i++)
            {
                resultBoxes[i].Location = new System.Drawing.Point(220, 37 + (i * 60));
                resultBoxes[i].Width = 180;
                resultBoxes[i].ReadOnly = true;
                this.groupBoxResults.Controls.Add(resultBoxes[i]);
            }

            // ------------------- BUTTONS -------------------
            this.btnVelocity = new System.Windows.Forms.Button();
            this.btnDistance = new System.Windows.Forms.Button();
            this.btnKelvin = new System.Windows.Forms.Button();
            this.btnHorizon = new System.Windows.Forms.Button();
            this.btnAll = new System.Windows.Forms.Button();

            this.btnVelocity.Text = "Calculate Velocity";
            this.btnDistance.Text = "Calculate Distance";
            this.btnKelvin.Text = "Convert to Kelvin";
            this.btnHorizon.Text = "Event Horizon Radius";
            this.btnAll.Text = "Calculate All";

            // Set button positions
            this.btnVelocity.Location = new System.Drawing.Point(600, 480);
            this.btnDistance.Location = new System.Drawing.Point(760, 480);
            this.btnKelvin.Location = new System.Drawing.Point(600, 530);
            this.btnHorizon.Location = new System.Drawing.Point(760, 530);
            this.btnAll.Location = new System.Drawing.Point(680, 580);

            // Assign events
            this.btnVelocity.Click += new System.EventHandler(this.btnVelocity_Click);
            this.btnDistance.Click += new System.EventHandler(this.btnDistance_Click);
            this.btnKelvin.Click += new System.EventHandler(this.btnKelvin_Click);
            this.btnHorizon.Click += new System.EventHandler(this.btnHorizon_Click);
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);

            // ------------------- FORM SETTINGS -------------------
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.groupBoxInput);
            this.Controls.Add(this.groupBoxResults);
            this.Controls.Add(this.btnVelocity);
            this.Controls.Add(this.btnDistance);
            this.Controls.Add(this.btnKelvin);
            this.Controls.Add(this.btnHorizon);
            this.Controls.Add(this.btnAll);

            this.MainMenuStrip = this.menuStrip1;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Astro Client – Interplanetary Calculator";
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
        }
        #endregion
    }
}
