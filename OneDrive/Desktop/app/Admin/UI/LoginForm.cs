namespace PerfumeSystem;

public class LoginForm : Form
{
    public static string CurrentUser = "";

    private AdminDL adminDL = new AdminDL();
    private TextBox txtUser;
    private TextBox txtPass;
    private int attempts = 0;

    public LoginForm()
    {
        Text = "MANAR FRAGRANCES - Login";
        Size = new Size(380, 340);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Label title = Ctl.MakeLabel(this, "MANAR FRAGRANCES", 70, 25);
        title.Font = new Font("Arial", 14, FontStyle.Bold);

        Ctl.MakeLabel(this, "Username:", 40, 85);
        txtUser = Ctl.MakeTextBox(this, 130, 82, 180);

        Ctl.MakeLabel(this, "Password:", 40, 125);
        txtPass = Ctl.MakeTextBox(this, 130, 122, 180);
        txtPass.UseSystemPasswordChar = true;

        Ctl.MakeButton(this, "Admin Login", 130, 170, 180, btnLogin_Click);
        Ctl.MakeButton(this, "Continue as Customer", 130, 215, 180, btnCustomer_Click);
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        string pass = txtPass.Text;

        if (user == "" || pass == "")
        {
            MessageBox.Show("Enter username and password");
            return;
        }

        if (adminDL.Login(user, pass))
        {
            CurrentUser = user;
            attempts = 0;
            txtPass.Clear();

            Hide();
            PerfumeForm f = new PerfumeForm();
            f.ShowDialog();
            Show();
        }
        else
        {
            attempts++;
            MessageBox.Show("Wrong username or password! Attempt " + attempts + "/3");

            if (attempts >= 3)
            {
                Close();
            }
        }
    }

    private void btnCustomer_Click(object sender, EventArgs e)
    {
        Hide();
        SaleForm f = new SaleForm(false);
        f.ShowDialog();
        Show();
    }
}
