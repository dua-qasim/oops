using Microsoft.Data.SqlClient;

namespace PerfumeSystem;

public class CustomerDL
{
    private List<Customer> Fetch(string sql, string value)
    {
        List<Customer> list = new List<Customer>();

        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            if (value != null)
                cmd.Parameters.AddWithValue("@v", value);

            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Customer(r.GetInt32(0), r.GetString(1), r.GetString(2)));
            }
            r.Close();
        }

        return list;
    }

    public List<Customer> GetAll()
    {
        return Fetch("SELECT Id, Name, Phone FROM Customers ORDER BY Id", null);
    }

    public List<Customer> Search(string text)
    {
        return Fetch("SELECT Id, Name, Phone FROM Customers WHERE Name LIKE @v OR Phone LIKE @v ORDER BY Id", "%" + text + "%");
    }

    public Customer FindByPhone(string phone)
    {
        List<Customer> list = Fetch("SELECT Id, Name, Phone FROM Customers WHERE Phone = @v", phone);
        if (list.Count > 0)
            return list[0];
        return null;
    }

    public void Add(Customer c)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Customers (Name, Phone) VALUES (@n, @p)", con);
            cmd.Parameters.AddWithValue("@n", c.Name);
            cmd.Parameters.AddWithValue("@p", c.Phone);
            cmd.ExecuteNonQuery();
        }
    }

    public void Update(Customer c)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Customers SET Name = @n, Phone = @p WHERE Id = @id", con);
            cmd.Parameters.AddWithValue("@n", c.Name);
            cmd.Parameters.AddWithValue("@p", c.Phone);
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.ExecuteNonQuery();
        }
    }

    public void Delete(int id)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Customers WHERE Id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
