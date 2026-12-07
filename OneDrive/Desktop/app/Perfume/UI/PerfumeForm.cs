namespace PerfumeSystem;

public class PerfumeForm : Form
{
    private PerfumeDL dl = new PerfumeDL();
    private TextBox txtName;
    private TextBox txtPrice;
    private TextBox txtQty;
    private TextBox txtSearch;
    private DataGridView grid;
    private int selectedId = 0;

    public PerfumeForm()
    {
        Text = "Perfumes - MANAR FRAGRANCES";
        Size = new Size(820, 560);
        StartPosition = FormStartPosition.CenterScreen;

        Ctl.MakeLabel(this, "Name:", 20, 20);
        txtName = Ctl.MakeTextBox(this, 90, 17, 180);
        Ctl.MakeLabel(this, "Price:", 290, 20);
        txtPrice = Ctl.MakeTextBox(this, 340, 17, 100);
        Ctl.MakeLabel(this, "Quantity:", 460, 20);
        txtQty = Ctl.MakeTextBox(this, 530, 17, 80);

        Ctl.MakeButton(this, "Add", 20, 60, 90, btnAdd_Click);
        Ctl.MakeButton(this, "Update", 120, 60, 90, btnUpdate_Click);
        Ctl.MakeButton(this, "Delete", 220, 60, 90, btnDelete_Click);
        Ctl.MakeButton(this, "Clear", 320, 60, 90, btnClear_Click);

        Ctl.MakeLabel(this, "Search:", 20, 108);
        txtSearch = Ctl.MakeTextBox(this, 90, 105, 180);
        Ctl.MakeButton(this, "Search", 280, 102, 90, btnSearch_Click);
        Ctl.MakeButton(this, "Sort A-Z", 380, 102, 90, btnSort_Click);
        Ctl.MakeButton(this, "Show All", 480, 102, 90, btnShowAll_Click);

        grid = Ctl.MakeGrid(this, 20, 145, 760, 280);
        grid.CellClick += grid_CellClick;

        Ctl.MakeButton(this, "Sales", 20, 450, 110, btnSales_Click);
        Ctl.MakeButton(this, "Customers", 140, 450, 110, btnCustomers_Click);
        Ctl.MakeButton(this, "Admins", 260, 450, 110, btnAdmins_Click);
        Ctl.MakeButton(this, "Logout", 670, 450, 110, btnLogout_Click);

        ShowList(dl.GetAll());
    }

    private void ShowList(List<Perfume> list)
    {
        grid.DataSource = list;
        ClearBoxes();
    }

    private void ClearBoxes()
    {
        txtName.Clear();
        txtPrice.Clear();
        txtQty.Clear();
        selectedId = 0;
    }

    private bool ReadInputs(out string name, out int price, out int qty)
    {
        name = txtName.Text.Trim();
        price = 0;
        qty = 0;

        if (name == "" || !int.TryParse(txtPrice.Text, out price) || !int.TryParse(txtQty.Text, out qty))
        {
            MessageBox.Show("Enter a valid name, price and quantity");
            return false;
        }

        if (price < 0 || qty < 0)
        {
            MessageBox.Show("Price and quantity cannot be negative");
            return false;
        }

        return true;
    }

    private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        DataGridViewRow row = grid.Rows[e.RowIndex];
        selectedId = (int)row.Cells["Id"].Value;
        txtName.Text = row.Cells["Name"].Value.ToString();
        txtPrice.Text = row.Cells["Price"].Value.ToString();
        txtQty.Text = row.Cells["Quantity"].Value.ToString();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        string name;
        int price;
        int qty;

        if (!ReadInputs(out name, out price, out qty))
            return;

        dl.Add(new Perfume(0, name, price, qty));
        ShowList(dl.GetAll());
        MessageBox.Show("Perfume added");
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Select a perfume from the list first");
            return;
        }

        string name;
        int price;
        int qty;

        if (!ReadInputs(out name, out price, out qty))
            return;

        dl.Update(new Perfume(selectedId, name, price, qty));
        ShowList(dl.GetAll());
        MessageBox.Show("Perfume updated");
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Select a perfume from the list first");
            return;
        }

        DialogResult answer = MessageBox.Show("Delete this perfume?", "Confirm", MessageBoxButtons.YesNo);
        if (answer == DialogResult.Yes)
        {
            dl.Delete(selectedId);
            ShowList(dl.GetAll());
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearBoxes();
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        ShowList(dl.Search(txtSearch.Text.Trim()));
    }

    private void btnSort_Click(object sender, EventArgs e)
    {
        ShowList(PerfumeBL.SortByName(dl.GetAll()));
    }

    private void btnShowAll_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        ShowList(dl.GetAll());
    }

    private void btnSales_Click(object sender, EventArgs e)
    {
        SaleForm f = new SaleForm(true);
        f.ShowDialog();
        ShowList(dl.GetAll());
    }

    private void btnCustomers_Click(object sender, EventArgs e)
    {
        CustomerForm f = new CustomerForm();
        f.ShowDialog();
    }

    private void btnAdmins_Click(object sender, EventArgs e)
    {
        AdminForm f = new AdminForm();
        f.ShowDialog();
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        Close();
    }
}
