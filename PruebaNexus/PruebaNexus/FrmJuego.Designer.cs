namespace PruebaNexus
{
    partial class FrmJuego
    {
        private System.ComponentModel.IContainer components = null;


        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelJuego;



        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }



        #region Código generado por el Diseñador


        private void InitializeComponent()
        {
            this.panelMenu = new System.Windows.Forms.Panel();
            this.panelJuego = new System.Windows.Forms.Panel();

            this.SuspendLayout();



            // 
            // panelMenu
            // 

            this.panelMenu.Dock =
                System.Windows.Forms.DockStyle.Fill;


            this.panelMenu.BackgroundImage =
                global::PruebaNexus.Properties.Resources.fondo;


            this.panelMenu.BackgroundImageLayout =
                System.Windows.Forms.ImageLayout.Stretch;


            this.panelMenu.Name = "panelMenu";



            // 
            // panelJuego
            // 

            this.panelJuego.Dock =
                System.Windows.Forms.DockStyle.Fill;


            this.panelJuego.BackColor =
                System.Drawing.Color.Black;


            this.panelJuego.Name =
                "panelJuego";


            this.panelJuego.Visible = false;




            // 
            // FrmJuego
            // 

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);


            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;



            this.ClientSize =
                new System.Drawing.Size(1200, 700);



            // IMPORTANTE:
            // El juego está encima del menú,
            // pero oculto inicialmente.

            this.Controls.Add(this.panelJuego);

            this.Controls.Add(this.panelMenu);



            this.FormBorderStyle =
                System.Windows.Forms.FormBorderStyle.None;



            this.Name =
                "FrmJuego";


            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;



            this.Text =
                "NEXUS";



            this.WindowState =
                System.Windows.Forms.FormWindowState.Maximized;



            this.DoubleBuffered = true;



            this.ResumeLayout(false);

        }


        #endregion
    }
}