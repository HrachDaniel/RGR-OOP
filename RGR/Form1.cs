using RGR.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RGR
{
    public partial class Form1 : Form
    {
        private Button currBtn;
        private Panel leftBorderBtn;
        private Form activeForm;

        // Кольори для 3 вкладок
        private static List<Color> colorButton = new List<Color>() {
            Color.FromArgb(235, 102, 0),   // Помаранчевий
            Color.FromArgb(66, 17, 189),   // Синій
            Color.FromArgb(2, 194, 50)     // Зелений
        };

        public Form1()
        {
            InitializeComponent();
            // 1. Налаштування кнопки Конвертації
            btnConvert.Image = Properties.Resources.icon_convert;
            btnConvert.ImageAlign = ContentAlignment.MiddleLeft;
            btnConvert.TextAlign = ContentAlignment.MiddleLeft;
            btnConvert.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnConvert.Padding = new Padding(10, 0, 0, 0);
            // 2. Налаштування кнопки Додавання
            btnAdd.Image = Properties.Resources.icon_add;
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.TextAlign = ContentAlignment.MiddleLeft;
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.Padding = new Padding(10, 0, 0, 0);
            // 3. Налаштування кнопки Множення
            btnMult.Image = Properties.Resources.icon_mult;
            btnMult.ImageAlign = ContentAlignment.MiddleLeft;
            btnMult.TextAlign = ContentAlignment.MiddleLeft;
            btnMult.TextImageRelation = TextImageRelation.ImageBeforeText;

            btnMult.Padding = new Padding(10, 0, 0, 0);
            panelTitle.BackColor = Color.FromArgb(50, 52, 77);
            panelLogo.BackColor = Color.FromArgb(51, 53, 78);
            panelMenu.BackColor = Color.FromArgb(50, 52, 77);
            btnConvert.BackColor = Color.FromArgb(50, 52, 77);
            btnAdd.BackColor = Color.FromArgb(50, 52, 77);
            btnMult.BackColor = Color.FromArgb(50, 52, 77);
            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(5, 60);
            panelMenu.Controls.Add(leftBorderBtn);
        }

        private void ActivateButton(object sender, Color color)
        {
            if (sender != null)
            {
                DisableButton();
                currBtn = (Button)sender;
                currBtn.BackColor = Color.FromArgb(38, 39, 59);

                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currBtn.Location.Y);
                leftBorderBtn.Height = currBtn.Height;
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();

                panelTitle.BackColor = color;
                panelLogo.BackColor = ChangeBrightness(color);
            }
        }

        private void DisableButton()
        {
            if (currBtn != null)
            {
                currBtn.BackColor = Color.FromArgb(50, 52, 77);
            }
        }

        private Color ChangeBrightness(Color color)
        {
            double red = color.R * 0.6;
            double green = color.G * 0.6;
            double blue = color.B * 0.6;
            return Color.FromArgb(color.A, (byte)red, (byte)green, (byte)blue);
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null) activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            this.panelDesktop.Controls.Add(childForm);
            this.panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // Обробники кнопок
        private void btnConvert_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, colorButton[0]);
            OpenChildForm(new FormConvert());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, colorButton[1]);
            OpenChildForm(new FormAdd());
        }

        private void btnMult_Click(object sender, EventArgs e)
        {
            ActivateButton(sender, colorButton[2]);
            OpenChildForm(new FormMult());
        }
    }
}