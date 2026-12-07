using Microsoft.Data.SqlClient;

namespace PerfumeSystem;

public class PerfumeDL
{
    private List<Perfume> Fetch(string sql, string value)
    {
        List<Perfume> list = new List<Perfume>();

        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(sql, con);
            if (value != null)
                cmd.Parameters.AddWithValue("@v", value);

            SqlDataReader r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Perfume(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetInt32(3)));
            }
            r.Close();
        }

        return list;
    }

    public List<Perfume> GetAll()
    {
        return Fetch("SELECT Id, Name, Price, Quantity FROM Perfumes ORDER BY Id", null);
    }

    public List<Perfume> Search(string text)
    {
        return Fetch("SELECT Id, Name, Price, Quantity FROM Perfumes WHERE Name LIKE @v ORDER BY Id", "%" + text + "%");
    }

    public Perfume FindByName(string name)
    {
        List<Perfume> list = Fetch("SELECT Id, Name, Price, Quantity FROM Perfumes WHERE Name = @v", name);
        if (list.Count > 0)
            return list[0];
        return null;
    }

    public void Add(Perfume p)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Perfumes (Name, Price, Quantity) VALUES (@n, @p, @q)", con);
            cmd.Parameters.AddWithValue("@n", p.Name);
            cmd.Parameters.AddWithValue("@p", p.Price);
            cmd.Parameters.AddWithValue("@q", p.Quantity);
            cmd.ExecuteNonQuery();
        }
    }

    public void Update(Perfume p)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("UPDATE Perfumes SET Name = @n, Price = @p, Quantity = @q WHERE Id = @id", con);
            cmd.Parameters.AddWithValue("@n", p.Name);
            cmd.Parameters.AddWithValue("@p", p.Price);
            cmd.Parameters.AddWithValue("@q", p.Quantity);
            cmd.Parameters.AddWithValue("@id", p.Id);
            cmd.ExecuteNonQuery();
        }
    }

    public void Delete(int id)
    {
        using (SqlConnection con = new SqlConnection(Db.ConnStr))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM Perfumes WHERE Id = @id", con);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
