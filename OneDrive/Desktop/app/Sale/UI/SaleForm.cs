namespace PerfumeSystem;

public class SaleForm : Form
{
    private PerfumeDL perfumeDL = new PerfumeDL();
    private CustomerDL customerDL = new CustomerDL();
    private SaleDL saleDL = new SaleDL();

    private TextBox txtName;
    private TextBox txtPhone;
    private TextBox txtQty;
    private ComboBox cmbPerfume;
    private Label lblPrice;
    private Label lblIncome;
    private DataGridView grid;
    private int selectedSaleId = 0;

    public SaleForm(bool isAdmin)
    {
        Text = "Buy Perfume - MANAR FRAGRANCES";
        Size = new Size(isAdmin ? 1000 : 400, 480);
        StartPosition = FormStartPosition.CenterScreen;

        Ctl.MakeLabel(this, "Customer Name:", 20, 25);
        txtName = Ctl.MakeTextBox(this, 140, 22, 200);

        Ctl.MakeLabel(this, "Phone (11 digits):", 20, 65);
        txtPhone = Ctl.MakeTextBox(this, 140, 62, 200);

        Ctl.MakeLabel(this, "Perfume:", 20, 105);
        cmbPerfume = new ComboBox();
        cmbPerfume.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPerfume.Location = new Point(140, 102);
        cmbPerfume.Width = 200;
        cmbPerfume.SelectedIndexChanged += cmbPerfume_SelectedIndexChanged;
        Controls.Add(cmbPerfume);

        lblPrice = Ctl.MakeLabel(this, "Price: -", 140, 135);

        Ctl.MakeLabel(this, "Quantity:", 20, 170);
        txtQty = Ctl.MakeTextBox(this, 140, 167, 100);

        Ctl.MakeButton(this, "Buy", 140, 210, 100, btnBuy_Click);
        Ctl.MakeButton(this, "Close", 250, 210, 90, btnClose_Click);

        LoadPerfumes();

        if (isAdmin)
        {
            grid = Ctl.MakeGrid(this, 400, 20, 560, 330);
            grid.CellClick += grid_CellClick;

            Ctl.MakeButton(this, "Update Customer Name", 400, 365, 170, btnUpdate_Click);
            Ctl.MakeButton(this, "Delete Sale", 580, 365, 110, btnDelete_Click);
            lblIncome = Ctl.MakeLabel(this, "Total Income: 0", 400, 410);
            Ctl.MakeLabel(this, "To update: select a sale, type new name in Customer Name box", 400, 430);

            ShowSales();
        }
    }

    private void LoadPerfumes()
    {
        cmbPerfume.Items.Clear();
        foreach (Perfume p in perfumeDL.GetAll())
        {
            cmbPerfume.Items.Add(p.Name);
        }
    }

    private void ShowSales()
    {
        List<Sale> list = saleDL.GetAll();
        grid.DataSource = list;
        lblIncome.Text = "Total Income: " + SaleBL.GetTotalIncome(list);
        selectedSaleId = 0;
    }

    private void cmbPerfume_SelectedIndexChanged(object sender, EventArgs e)
    {
        Perfume p = perfumeDL.FindByName(cmbPerfume.Text);
        if (p != null)
        {
            lblPrice.Text = "Price: " + p.Price + "    In stock: " + p.Quantity;
        }
    }

    private void btnBuy_Click(object sender, EventArgs e)
    {
        string name = txtName.Text.Trim();
        string phone = txtPhone.Text.Trim();
        int qty;

        if (name == "" || cmbPerfume.SelectedIndex < 0 || !int.TryParse(txtQty.Text, out qty))
        {
            MessageBox.Show("Fill name, perfume and a valid quantity");
            return;
        }

        if (qty <= 0)
        {
            MessageBox.Show("Quantity must be more than 0");
            return;
        }

        if (!CustomerBL.IsValidPhone(phone))
        {
            MessageBox.Show("Phone must be 11 digits");
            return;
        }

        Perfume p = perfumeDL.FindByName(cmbPerfume.Text);
        if (p == null)
        {
            MessageBox.Show("Perfume not found");
            return;
        }

        if (!PerfumeBL.HasStock(p, qty))
        {
            MessageBox.Show("Not enough stock! Only " + p.Quantity + " left");
            return;
        }

        Customer c = customerDL.FindByPhone(phone);
        if (c == null)
        {
            c = new Customer(0, name, phone);
            customerDL.Add(c);
        }

        int bill = PerfumeBL.GetBill(p, qty);

        Perfume updated = new Perfume(p);
        updated.Quantity = p.Quantity - qty;
        perfumeDL.Update(updated);

        saleDL.Add(new Sale(0, c.Name, p.Name, qty, bill));

        MessageBox.Show("Customer: " + c.Name + "\nPerfume: " + p.Name + "\nQuantity: " + qty + "\nTotal Bill: " + bill, "Receipt");

        txtQty.Clear();
        lblPrice.Text = "Price: " + updated.Price + "    In stock: " + updated.Quantity;

        if (grid != null)
        {
            ShowSales();
        }
    }

    private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        selectedSaleId = (int)grid.Rows[e.RowIndex].Cells["Id"].Value;
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedSaleId == 0)
        {
            MessageBox.Show("Select a sale from the list first");
            return;
        }

        if (txtName.Text.Trim() == "")
        {
            MessageBox.Show("Type the new customer name in the Customer Name box");
            return;
        }

        saleDL.UpdateCustomerName(selectedSaleId, txtName.Text.Trim());
        ShowSales();
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedSaleId == 0)
        {
            MessageBox.Show("Select a sale from the list first");
            return;
        }

        DialogResult answer = MessageBox.Show("Delete this sale?", "Confirm", MessageBoxButtons.YesNo);
        if (answer == DialogResult.Yes)
        {
            saleDL.Delete(selectedSaleId);
            ShowSales();
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
