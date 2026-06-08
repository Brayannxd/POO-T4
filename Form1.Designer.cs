partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblEstado = new System.Windows.Forms.Label();
        this.txtDigitos = new System.Windows.Forms.TextBox();
        this.panel = new System.Windows.Forms.Panel();
        this.btnTimer = new System.Windows.Forms.Button();
        this.SuspendLayout();

        this.lblEstado.Text = "Activo";
        this.lblEstado.Location = new System.Drawing.Point(20, 20);
        this.lblEstado.Size = new System.Drawing.Size(200, 30);
        this.lblEstado.Font = new System.Drawing.Font("Arial", 12F);
        this.lblEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblEstado.Cursor = System.Windows.Forms.Cursors.Hand;

        this.txtDigitos.Location = new System.Drawing.Point(20, 65);
        this.txtDigitos.Size = new System.Drawing.Size(200, 23);

        this.panel.Location = new System.Drawing.Point(20, 105);
        this.panel.Size = new System.Drawing.Size(340, 180);
        this.panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.panel.BackColor = System.Drawing.Color.LightGray;

        this.btnTimer.Text = "Iniciar Timer";
        this.btnTimer.Location = new System.Drawing.Point(20, 300);
        this.btnTimer.Size = new System.Drawing.Size(120, 30);

        this.ClientSize = new System.Drawing.Size(390, 350);
        this.Controls.AddRange(new System.Windows.Forms.Control[] {
            lblEstado, txtDigitos, panel, btnTimer
        });
        this.Text = "Eventos C#";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblEstado;
    private System.Windows.Forms.TextBox txtDigitos;
    private System.Windows.Forms.Panel panel;
    private System.Windows.Forms.Button btnTimer;
}