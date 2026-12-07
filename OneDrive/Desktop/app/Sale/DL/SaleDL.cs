using Microsoft.Data.SqlClient;

namespace PerfumeSystem;

public class SaleDL
{
    public List<Sale> GetAll()
    {
        List<Sale> list = new List<Sale>();

        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT Id, CustomerName, PerfumeName, Quantity, Bill FROM Sales ORDER BY Id", con);
            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Sale(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), r.GetInt32(4)));
            }
            r.Close();
        }

        return list;
    }

    public void Add(Sale s)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Sales (CustomerName, PerfumeName, Quantity, Bill) VALUES (@c, @p, @q, @b)", con);
            cmd.Parameters.AddWithValue("@c", s.CustomerName);
            cmd.Parameters.AddWithValue("@p", s.PerfumeName);
            cmd.Parameters.AddWithValue("@q", s.Quantity);
            cmd.Parameters.AddWithValue("@b", s.Bill);
            cmd.ExecuteNonQuery();
        }
    }

    public void UpdateCustomerName(int id, string newName)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Sales SET CustomerName = @n WHERE Id = @id", con);
            cmd.Parameters.AddWithValue("@n", newName);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public void Delete(int id)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Sales WHERE Id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
