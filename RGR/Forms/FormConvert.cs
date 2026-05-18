using RGR.Logic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RGR.Forms
{
    public partial class FormConvert : Form
    {
        private TextBox txtInput, txtResult;
        private ComboBox cbFrom, cbTo;
        private Button btnCalc;

        public FormConvert()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 2;
            layout.RowCount = 4;
            layout.Padding = new Padding(20);

            Padding inputMargin = new Padding(20, 5, 3, 5);
            Padding buttonMargin = new Padding(3, 10, 3, 3);
            Padding resultMargin = new Padding(20, 13, 3, 3);

            layout.Controls.Add(new Label { Text = "Число для конвертації:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            txtInput = new TextBox { Width = 250, Font = new Font("Segoe UI", 12), Margin = inputMargin };
            layout.Controls.Add(txtInput, 1, 0);

            layout.Controls.Add(new Label { Text = "Поточна система числення:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            cbFrom = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 12), Margin = inputMargin }; // Додано Margin
            cbFrom.Items.AddRange(new string[] { "2", "8", "10", "16" });
            cbFrom.SelectedIndex = 2;
            layout.Controls.Add(cbFrom, 1, 1);

            layout.Controls.Add(new Label { Text = "Цільова система числення:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            cbTo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 12), Margin = inputMargin }; // Додано Margin
            cbTo.Items.AddRange(new string[] { "2", "8", "10", "16" });
            cbTo.SelectedIndex = 0;
            layout.Controls.Add(cbTo, 1, 2);

            btnCalc = new Button { Text = "Конвертувати", Width = 150, Height = 40, BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = buttonMargin }; // Приспустили
            btnCalc.FlatAppearance.BorderSize = 0;
            btnCalc.Click += BtnCalc_Click;
            layout.Controls.Add(btnCalc, 0, 3);

            txtResult = new TextBox { Width = 250, Font = new Font("Segoe UI", 12, FontStyle.Bold), ReadOnly = true, Margin = resultMargin }; // Приспустили та відсунули
            layout.Controls.Add(txtResult, 1, 3);

            this.BackColor = Color.WhiteSmoke;
            this.Controls.Add(layout);
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                int fromBase = Convert.ToInt32(cbFrom.SelectedItem);
                int toBase = Convert.ToInt32(cbTo.SelectedItem);
                txtResult.Text = NumeralSystemOperations.ConvertBase(txtInput.Text, fromBase, toBase);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка конвертації", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}