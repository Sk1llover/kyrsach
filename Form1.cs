using Minesweeper.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Minesweeper
{
    public partial class Form1 : Form
    {
        public enum GameMode {None, Standard, Advanced }
        public GameMode CurrentGameMode {  get; private set; } = GameMode.None;
        private FormWindowState originalWindowState;
        private Size originalFormSize;
        private Point labelOriginalLocation;
        private Point button1OriginalLocation;
        private Point button2OriginalLocation;
        private Point button3OriginalLocation;
        private Point button4OriginalLocation;

        public Form1()
        {
            InitializeComponent();
            originalWindowState = this.WindowState;
            originalFormSize = this.Size;
            labelOriginalLocation = label1.Location;
            button1OriginalLocation = button1.Location;
            button2OriginalLocation = button2.Location;
            button3OriginalLocation = button3.Location;
            button4OriginalLocation = button4.Location;
            StartPosition = FormStartPosition.CenterScreen;


            VisibleMetod(true);
        }

        public void button1_Click(object sender, EventArgs e)
        {
            CurrentGameMode = GameMode.Standard;
            VisibleMetod(false);
            MapController.initialization(this);
        }

        public void button2_Click(object sender, EventArgs e)
        {
            CurrentGameMode = GameMode.Advanced;
            VisibleMetod(false);
            BigMapController.initialization(this);
        }

        public void VisibleMetod(bool visible)
        {
            label1.Visible = visible;
            button1.Visible = visible;
            button2.Visible = visible;
            button3.Visible = visible;
            button4.Visible = visible;
        }

        public void RestoreMenu()
        {
            SuspendLayout();

            this.Size = originalFormSize;

            Controls.Clear();

            label1.Location = labelOriginalLocation;
            button1.Location = button1OriginalLocation;
            button2.Location = button2OriginalLocation;
            button3.Location = button3OriginalLocation;
            button4.Location = button4OriginalLocation;
            this.WindowState = originalWindowState;

            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button4);

            VisibleMetod(true);

            ResumeLayout();

            this.Refresh();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private Form3 form3;
        private void button3_Click(object sender, EventArgs e)
        {
            if (form3 == null || form3.IsDisposed)
            {
                form3 = new Form3();
                form3.Show();
            }
            else
            {
                form3.BringToFront();

                form3.WindowState = FormWindowState.Normal;
                form3.Activate();
            }
        }
    }
}
