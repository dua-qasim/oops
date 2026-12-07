namespace PerfumeSystem;

public class CustomerForm : Form
{
    private CustomerDL dl = new CustomerDL();
    private TextBox txtName;
    private TextBox txtPhone;
    private TextBox txtSearch;
    private DataGridView grid;
    private int selectedId = 0;

    public CustomerForm()
    {
        Text = "Customers - MANAR FRAGRANCES";
        Size = new Size(720, 540);
        StartPosition = FormStartPosition.CenterScreen;

        Ctl.MakeLabel(this, "Name:", 20, 20);
        txtName = Ctl.MakeTextBox(this, 90, 17, 200);
        Ctl.MakeLabel(this, "Phone:", 320, 20);
        txtPhone = Ctl.MakeTextBox(this, 380, 17, 150);

        Ctl.MakeButton(this, "Add", 20, 60, 90, btnAdd_Click);
        Ctl.MakeButton(this, "Update", 120, 60, 90, btnUpdate_Click);
        Ctl.MakeButton(this, "Delete", 220, 60, 90, btnDelete_Click);
        Ctl.MakeButton(this, "Clear", 320, 60, 90, btnClear_Click);

        Ctl.MakeLabel(this, "Search:", 20, 108);
        txtSearch = Ctl.MakeTextBox(this, 90, 105, 200);
        Ctl.MakeButton(this, "Search", 300, 102, 90, btnSearch_Click);
        Ctl.MakeButton(this, "Sort A-Z", 400, 102, 90, btnSort_Click);
        Ctl.MakeButton(this, "Show All", 500, 102, 90, btnShowAll_Click);

        grid = Ctl.MakeGrid(this, 20, 145, 660, 290);
        grid.CellClick += grid_CellClick;

        Ctl.MakeButton(this, "Close", 570, 450, 110, btnClose_Click);

        ShowList(dl.GetAll());
    }

    private void ShowList(List<Customer> list)
    {
        grid.DataSource = list;
        ClearBoxes();
    }

    private void ClearBoxes()
    {
        txtName.Clear();
        txtPhone.Clear();
        selectedId = 0;
    }

    private bool CheckInputs()
    {
        if (txtName.Text.Trim() == "")
        {
            MessageBox.Show("Enter customer name");
            return false;
        }

        if (!CustomerBL.IsValidPhone(txtPhone.Text.Trim()))
        {
            MessageBox.Show("Phone must be 11 digits");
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
        txtPhone.Text = row.Cells["Phone"].Value.ToString();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!CheckInputs())
            return;

        string phone = txtPhone.Text.Trim();

        if (dl.FindByPhone(phone) != null)
        {
            MessageBox.Show("This phone is already registered");
            return;
        }

        dl.Add(new Customer(0, txtName.Text.Trim(), phone));
        ShowList(dl.GetAll());
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Select a customer from the list first");
            return;
        }

        if (!CheckInputs())
            return;

        string phone = txtPhone.Text.Trim();
        Customer old = dl.FindByPhone(phone);

        if (old != null && old.Id != selectedId)
        {
            MessageBox.Show("This phone belongs to another customer");
            return;
        }

        dl.Update(new Customer(selectedId, txtName.Text.Trim(), phone));
        ShowList(dl.GetAll());
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId == 0)
        {
            MessageBox.Show("Select a customer from the list first");
            return;
        }

        DialogResult answer = MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo);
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
        ShowList(CustomerBL.SortByName(dl.GetAll()));
    }

    private void btnShowAll_Click(object sender, EventArgs e)
    {
        txtSearch.Clear();
        ShowList(dl.GetAll());
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
