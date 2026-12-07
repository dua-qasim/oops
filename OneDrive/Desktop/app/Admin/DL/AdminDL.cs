using Microsoft.Data.SqlClient;

namespace PerfumeSystem;

public class AdminDL
{
    public List<Admin> GetAll()
    {
        List<Admin> list = new List<Admin>();

        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Username, Password FROM Admins ORDER BY Id", con);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Admin(r.GetString(0), r.GetString(1)));
            }
            r.Close();
        }

        return list;
    }

    public bool Login(string username, string password)
    {
        foreach (Admin a in GetAll())
        {
            if (AdminBL.IsMatch(a, username, password))
                return true;
        }
        return false;
    }

    public bool Add(Admin a)
    {
        foreach (Admin old in GetAll())
        {
            if (old.Username == a.Username)
                return false;
        }

        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Admins (Username, Password) VALUES (@u, @p)", con);
            cmd.Parameters.AddWithValue("@u", a.Username);
            cmd.Parameters.AddWithValue("@p", a.Password);
            cmd.ExecuteNonQuery();
        }
        return true;
    }

    public bool ChangePassword(string username, string newPassword)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Admins SET Password = @p WHERE Username = @u", con);
            cmd.Parameters.AddWithValue("@p", newPassword);
            cmd.Parameters.AddWithValue("@u", username);
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    public bool Delete(string username)
    {
        if (GetAll().Count <= 1)
            return false;

        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Admins WHERE Username = @u", con);
            cmd.Parameters.AddWithValue("@u", username);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
