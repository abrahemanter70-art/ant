using System;
using System.Windows.Forms;

namespace project_of_oop2
{
    public partial class Form1 : Form
    {
        private decimal total;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetupGrid();

            TextBox[] numberBoxes = {
                textBox_phone, txtshawarmadouble, txtshawarmasyrian,
                txtshawarmabox, txtcrispyarabic, txtshawarmaarabic
            };
            foreach (TextBox box in numberBoxes)
            {
                box.KeyPress += textBox_phone_KeyPress;
            }

            TextBox[] qtyBoxes = {
                txtshawarmadouble, txtshawarmasyrian, txtshawarmabox,
                txtcrispyarabic, txtshawarmaarabic
            };
            foreach (TextBox box in qtyBoxes)
            {
                box.TextChanged += QtyBox_TextChanged;
            }

            CheckBox[] checks = {
                checkBox_2piece, checkBox_4piece, checkBox_6piece,
                checkBox_barbecue, checkBox_spicy, checkBox_cheese, checkBox_toum,
                checkBox_ranch, checkBox_bigTasty, checkBox_buffalo, checkBox_mayonnaise,
                checkBox_rizo, checkBox_fries, checkBox_basmati, checkBox_coleslaw,
                checkBox_cucumberpickles, checkBox_tahini, checkBox_mixedpickles,
                checkBox_musahab, checkBox_cocacola, checkBox_pepsi,
                checkBox_sevenup, checkBox_water
            };
            foreach (CheckBox check in checks)
            {
                check.CheckedChanged += CheckBox_CheckedChanged;
            }

            UpdateOrder();
        }

        private void QtyBox_TextChanged(object sender, EventArgs e)
        {
            UpdateOrder();
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            UpdateOrder();
        }

        private void SetupGrid()
        {
            dgvOrder.Columns.Clear();
            dgvOrder.Columns.Add("Item", "الصنف");
            dgvOrder.Columns.Add("Qty", "الكمية");
            dgvOrder.Columns.Add("Price", "السعر");
            dgvOrder.Columns.Add("Sum", "الإجمالي");

            dgvOrder.RightToLeft = RightToLeft.Yes;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.ReadOnly = true;
            dgvOrder.RowHeadersVisible = false;
        }

        private void UpdateOrder()
        {
            dgvOrder.Rows.Clear();
            total = 0;

            AddCheck(checkBox_2piece, 65);
            AddCheck(checkBox_4piece, 120);
            AddCheck(checkBox_6piece, 160);

            AddCheck(checkBox_barbecue, 10);
            AddCheck(checkBox_spicy, 10);
            AddCheck(checkBox_cheese, 10);
            AddCheck(checkBox_toum, 10);
            AddCheck(checkBox_ranch, 15);
            AddCheck(checkBox_bigTasty, 15);
            AddCheck(checkBox_buffalo, 15);
            AddCheck(checkBox_mayonnaise, 10);

            AddCheck(checkBox_rizo, 30);
            AddCheck(checkBox_fries, 20);
            AddCheck(checkBox_basmati, 25);
            AddCheck(checkBox_coleslaw, 25);
            AddCheck(checkBox_cucumberpickles, 15);
            AddCheck(checkBox_tahini, 10);
            AddCheck(checkBox_mixedpickles, 15);
            AddCheck(checkBox_musahab, 30);
            AddCheck(checkBox_cocacola, 15);
            AddCheck(checkBox_pepsi, 15);
            AddCheck(checkBox_sevenup, 15);
            AddCheck(checkBox_water, 10);

            AddItem("شاورما عربي دبل", GetQuantity(txtshawarmadouble), 150);
            AddItem("شاورما فراخ سوري", GetQuantity(txtshawarmasyrian), 85);
            AddItem("بوكس شاورما", GetQuantity(txtshawarmabox), 430);
            AddItem("كرسبي عربي", GetQuantity(txtcrispyarabic), 110);
            AddItem("شاورما عربي", GetQuantity(txtshawarmaarabic), 100);

            label_price.Text = "Total: " + total + " EGP";
        }

        private void AddCheck(CheckBox check, decimal price)
        {
            if (check.Checked)
            {
                string itemName = check.Text;
                int bracketIndex = itemName.IndexOf('(');
                if (bracketIndex > 0)
                {
                    itemName = itemName.Substring(0, bracketIndex).Trim();
                }
                AddItem(itemName, 1, price);
            }
        }

        private void AddItem(string name, int qty, decimal price)
        {
            if (qty <= 0) return;
            dgvOrder.Rows.Add(name, qty, price, qty * price);
            total += qty * price;
        }

        private int GetQuantity(TextBox txt)
        {
            int qty;
            if (int.TryParse(txt.Text.Trim(), out qty) && qty > 0)
            {
                return qty;
            }
            return 0;
        }

        private void btn_total_Click(object sender, EventArgs e)
        {
            UpdateOrder();
        }

        private void btn_print_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("الطلب فاضي");
                return;
            }

            if (radioButton_delivery.Checked &&
                (string.IsNullOrWhiteSpace(textBox_phone.Text) ||
                 string.IsNullOrWhiteSpace(textBox_address.Text)))
            {
                MessageBox.Show("اكتب رقم التليفون والعنوان");
                return;
            }

            MessageBox.Show("تم إرسال طلبك بنجاح!", "Order Confirmed",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_neworder_Click(object sender, EventArgs e)
        {
            ClearControls(this);
            textBox_address.Enabled = false;
            UpdateOrder();
            textBox_customername.Focus();
        }

        private void ClearControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
                else if (c is CheckBox)
                {
                    ((CheckBox)c).Checked = false;
                }
                else if (c is RadioButton)
                {
                    ((RadioButton)c).Checked = false;
                }

                if (c is GroupBox || c is Panel)
                {
                    foreach (Control inner in c.Controls)
                    {
                        if (inner is TextBox) ((TextBox)inner).Clear();
                        else if (inner is CheckBox) ((CheckBox)inner).Checked = false;
                        else if (inner is RadioButton) ((RadioButton)inner).Checked = false;
                    }
                }
            }
        }

        private void radioButton_delivery_CheckedChanged(object sender, EventArgs e)
        {
            textBox_address.Enabled = radioButton_delivery.Checked;
            if (!radioButton_delivery.Checked)
            {
                textBox_address.Clear();
            }
        }

        private void textBox_phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("الرجاء ادخال ارقام فقط !!!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuclear_Click(object sender, EventArgs e)
        {
            btn_neworder.PerformClick();
        }

        private void mnuexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuaabout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("مرحباً بكم في مطعم تشيكن ميكس يوما سعيدا", "About",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        
        private void lab_order_Click(object sender, EventArgs e) 
        {
        
        }
        private void label20_Click(object sender, EventArgs e) 
        {

        }
        private void checkBox_toum_CheckedChanged(object sender, EventArgs e) 
        {

        }
        private void groupBox_shawarma_Enter(object sender, EventArgs e) 
        {

        }
        private void grboxkentucky_Enter(object sender, EventArgs e) 
        {
            
        }

        private void label_shawarmaarabic_Click(object sender, EventArgs e)
        {

        }

        private void label_shawarmadouble_Click(object sender, EventArgs e)
        {

        }

        private void checkBox_cucumberpickles_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox_4piece_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Date: " + DateTime.Now.ToString("dd/MM/yyyy  HH:mm");
        }
    }
}