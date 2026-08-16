namespace SISTEMA_DE_REGISTRO_CAMARAS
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MENUToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.hABITANTESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aPORTACIONESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vISITANTESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iNCIDENTESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rEPORTESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.MENU = new System.Windows.Forms.MenuStrip();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MENUToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 96);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // MENUToolStripMenuItem
            // 
            this.MENUToolStripMenuItem.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.MENUToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hABITANTESToolStripMenuItem,
            this.aPORTACIONESToolStripMenuItem,
            this.vISITANTESToolStripMenuItem,
            this.iNCIDENTESToolStripMenuItem,
            this.rToolStripMenuItem,
            this.rEPORTESToolStripMenuItem});
            this.MENUToolStripMenuItem.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.menu_icon_13;
            this.MENUToolStripMenuItem.Name = "MENUToolStripMenuItem";
            this.MENUToolStripMenuItem.Size = new System.Drawing.Size(85, 24);
            this.MENUToolStripMenuItem.Text = "MENU";
            this.MENUToolStripMenuItem.Click += new System.EventHandler(this.iNICIOToolStripMenuItem_Click_1);
            // 
            // hABITANTESToolStripMenuItem
            // 
            this.hABITANTESToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.hABITANTESToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.hABITANTESToolStripMenuItem.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.ICONO_INICIO;
            this.hABITANTESToolStripMenuItem.Name = "hABITANTESToolStripMenuItem";
            this.hABITANTESToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.hABITANTESToolStripMenuItem.Text = "INICIO";
            this.hABITANTESToolStripMenuItem.Click += new System.EventHandler(this.hABITANTESToolStripMenuItem_Click);
            // 
            // aPORTACIONESToolStripMenuItem
            // 
            this.aPORTACIONESToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.aPORTACIONESToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.aPORTACIONESToolStripMenuItem.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.HABITANTESICONO;
            this.aPORTACIONESToolStripMenuItem.Name = "aPORTACIONESToolStripMenuItem";
            this.aPORTACIONESToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.aPORTACIONESToolStripMenuItem.Text = "HABITANTES";
            // 
            // vISITANTESToolStripMenuItem
            // 
            this.vISITANTESToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.vISITANTESToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.vISITANTESToolStripMenuItem.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.APORTACIONES;
            this.vISITANTESToolStripMenuItem.Name = "vISITANTESToolStripMenuItem";
            this.vISITANTESToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.vISITANTESToolStripMenuItem.Text = "APORTACIONES";
            // 
            // iNCIDENTESToolStripMenuItem
            // 
            this.iNCIDENTESToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.iNCIDENTESToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.iNCIDENTESToolStripMenuItem.Checked = true;
            this.iNCIDENTESToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.iNCIDENTESToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.iNCIDENTESToolStripMenuItem.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.VISITANTES;
            this.iNCIDENTESToolStripMenuItem.Name = "iNCIDENTESToolStripMenuItem";
            this.iNCIDENTESToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.iNCIDENTESToolStripMenuItem.Text = "VISITANTES";
            // 
            // rToolStripMenuItem
            // 
            this.rToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.rToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.rToolStripMenuItem.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.INCIDENTES;
            this.rToolStripMenuItem.Name = "rToolStripMenuItem";
            this.rToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.rToolStripMenuItem.Text = "INCIDENTES";
            // 
            // rEPORTESToolStripMenuItem
            // 
            this.rEPORTESToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.rEPORTESToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.rEPORTESToolStripMenuItem.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.REPORTES;
            this.rEPORTESToolStripMenuItem.Name = "rEPORTESToolStripMenuItem";
            this.rEPORTESToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.rEPORTESToolStripMenuItem.Text = "REPORTES";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 3;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.DimGray;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.SteelBlue;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Image = global::SISTEMA_DE_REGISTRO_CAMARAS.Properties.Resources.CAMARA;
            this.label1.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.label1.Location = new System.Drawing.Point(12, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(391, 37);
            this.label1.TabIndex = 2;
            this.label1.Text = "COMUNIDAD MASFERRER";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // MENU
            // 
            this.MENU.AutoSize = false;
            this.MENU.BackColor = System.Drawing.Color.SteelBlue;
            this.MENU.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MENU.Location = new System.Drawing.Point(0, 0);
            this.MENU.Name = "MENU";
            this.MENU.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.MENU.Size = new System.Drawing.Size(800, 96);
            this.MENU.TabIndex = 1;
            this.MENU.Text = "MENU";
            this.MENU.TextDirection = System.Windows.Forms.ToolStripTextDirection.Vertical270;
            this.MENU.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip2_ItemClicked);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 660);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.MENU);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip MENU;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripMenuItem MENUToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem hABITANTESToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aPORTACIONESToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vISITANTESToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iNCIDENTESToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rToolStripMenuItem;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripMenuItem rEPORTESToolStripMenuItem;
    }
}

