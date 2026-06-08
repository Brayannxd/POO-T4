using System;
using System.Drawing;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private Timer timer = new Timer();
    private int segundos = 0;

    public Form1()
    {
        InitializeComponent();

        lblEstado.Click += (s, e) =>
        {
            lblEstado.Text = lblEstado.Text == "Activo" ? "Inactivo" : "Activo";
        };

        txtDigitos.KeyPress += (s, e) =>
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        };

        panel.AllowDrop = true;
        panel.DragEnter += (s, e) =>
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        };
        panel.DragDrop += (s, e) =>
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0)
            {
                try
                {
                    panel.BackgroundImage = Image.FromFile(files[0]);
                    panel.BackgroundImageLayout = ImageLayout.Stretch;
                }
                catch { }
            }
        };

        timer.Interval = 1000;
        timer.Tick += (s, e) =>
        {
            segundos++;
            lblEstado.Text = "Tiempo: " + segundos + "s";
        };

        btnTimer.Click += (s, e) =>
        {
            if (timer.Enabled)
            {
                timer.Stop();
                btnTimer.Text = "Iniciar Timer";
                segundos = 0;
            }
            else
            {
                timer.Start();
                btnTimer.Text = "Detener Timer";
            }
        };
    }
}