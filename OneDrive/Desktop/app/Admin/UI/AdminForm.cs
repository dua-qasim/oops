namespace PerfumeSystem;

public class AdminForm : Form
{
    private AdminDL dl = new AdminDL();
    private TextBox txtUser;
    private TextBox txtPass;
    private DataGridView grid;
    private string selectedUser = "";

    public AdminForm()
    {
        Text = "Admins - MANAR FRAGRANCES";
        Size = new Size(520, 480);
        StartPosition = FormStartPosition.CenterScreen;

        Ctl.MakeLabel(this, "Username:", 20, 20);
        txtUser = Ctl.MakeTextBox(this, 100, 17, 160);
        Ctl.MakeLabel(this, "Password:", 20, 60);
        txtPass = Ctl.MakeTextBox(this, 100, 57, 160);
        txtPass.UseSystemPasswordChar = true;

        Ctl.MakeButton(this, "Add Admin", 290, 15, 170, btnAdd_Click);
        Ctl.MakeButton(this, "Change My Password", 290, 55, 170, btnChange_Click);

        grid = Ctl.MakeGrid(this, 20, 105, 460, 240);
        grid.CellClick += grid_CellClick;

        Ctl.MakeButton(this, "Delete Selected", 20, 365, 140, btnDelete_Click);
        Ctl.MakeButton(this, "Close", 370, 365, 110, btnClose_Click);

        ShowList();
    }

    private void ShowList()
    {
        grid.DataSource = dl.GetAll();

        if (grid.Columns["Password"] != null)
        {
            grid.Columns["Password"].Visible = false;
        }

        selectedUser = "";
        txtUser.Clear();
        txtPass.Clear();
    }

    private void grid_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        selectedUser = grid.Rows[e.RowIndex].Cells["Username"].Value.ToString();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        string pass = txtPass.Text;

        if (user == "" || pass == "")
        {
            MessageBox.Show("Enter username and password");
            return;
        }

        if (dl.Add(new Admin(user, pass)))
        {
            ShowList();
            MessageBox.Show("Admin added");
        }
        else
        {
            MessageBox.Show("Username already exists");
        }
    }

    private void btnChange_Click(object sender, EventArgs e)
    {
        if (txtPass.Text == "")
        {
            MessageBox.Show("Type the new password in the Password box");
            return;
        }

        if (dl.ChangePassword(LoginForm.CurrentUser, txtPass.Text))
        {
            ShowList();
            MessageBox.Show("Password changed");
        }
        else
        {
            MessageBox.Show("Could not change password");
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedUser == "")
        {
            MessageBox.Show("Select an admin from the list first");
            return;
        }

        if (selectedUser == LoginForm.CurrentUser)
        {
            MessageBox.Show("You cannot delete yourself");
            return;
        }

        if (dl.Delete(selectedUser))
        {
            ShowList();
        }
        else
        {
            MessageBox.Show("Cannot delete the last admin");
        }
    }

    private void btnClose_Click(object sender, EventArgs e)
    {
        Close();
    }
}
