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
    public partial class FormMult : Form
    {
        private TextBox txtNum1, txtNum2, txtResult;
        private ComboBox cbBase1, cbBase2, cbBaseRes;
        private Button btnCalc;

        public FormMult()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 3;
            layout.RowCount = 4;
            layout.Padding = new Padding(20);

            Padding buttonMargin = new Padding(3, 10, 3, 3);
            Padding resultMargin = new Padding(0, 13, 3, 3);

            // Рядок 0: Перший множник
            layout.Controls.Add(new Label { Text = "Перший множник:", AutoSize = true, Anchor = AnchorStyles.Left, }, 0, 0);
            txtNum1 = new TextBox { Width = 200, Font = new Font("Segoe UI", 12) };
            layout.Controls.Add(txtNum1, 1, 0);
            cbBase1 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 60, Font = new Font("Segoe UI", 12) };
            cbBase1.Items.AddRange(new string[] { "2", "8", "10", "16" }); cbBase1.SelectedIndex = 2;
            layout.Controls.Add(cbBase1, 2, 0);

            // Рядок 1: Другий множник
            layout.Controls.Add(new Label { Text = "Другий множник:", AutoSize = true, Anchor = AnchorStyles.Left, }, 0, 1);
            txtNum2 = new TextBox { Width = 200, Font = new Font("Segoe UI", 12) };
            layout.Controls.Add(txtNum2, 1, 1);
            cbBase2 = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 60, Font = new Font("Segoe UI", 12) };
            cbBase2.Items.AddRange(new string[] { "2", "8", "10", "16" }); cbBase2.SelectedIndex = 2;
            layout.Controls.Add(cbBase2, 2, 1);

            // Рядок 2: Система результату
            layout.Controls.Add(new Label { Text = "Система числення результату:", AutoSize = true, Anchor = AnchorStyles.Left, }, 0, 2);
            cbBaseRes = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 60, Font = new Font("Segoe UI", 12) };
            cbBaseRes.Items.AddRange(new string[] { "2", "8", "10", "16" }); cbBaseRes.SelectedIndex = 2;
            layout.Controls.Add(cbBaseRes, 2, 2);

            // Рядок 3: Кнопка і результат
            btnCalc = new Button { Text = "Помножити", Width = 150, Height = 40, BackColor = Color.LightGray, FlatStyle = FlatStyle.Flat, Margin = buttonMargin };
            btnCalc.FlatAppearance.BorderSize = 0;
            btnCalc.Click += BtnCalc_Click;
            layout.Controls.Add(btnCalc, 0, 3);

            txtResult = new TextBox { Width = 200, Font = new Font("Segoe UI", 12, FontStyle.Bold), ReadOnly = true, Margin = resultMargin };
            layout.Controls.Add(txtResult, 1, 3);

            this.Controls.Add(layout);
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            try
            {
                int b1 = Convert.ToInt32(cbBase1.SelectedItem);
                int b2 = Convert.ToInt32(cbBase2.SelectedItem);
                int bRes = Convert.ToInt32(cbBaseRes.SelectedItem);

                // Виклик методу множення з нашого класу логіки
                txtResult.Text = NumeralSystemOperations.Multiply(txtNum1.Text, b1, txtNum2.Text, b2, bRes);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка множення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}