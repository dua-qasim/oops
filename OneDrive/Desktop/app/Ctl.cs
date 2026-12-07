namespace PerfumeSystem;

public static class Ctl
{
    public static Label MakeLabel(Form f, string text, int x, int y)
    {
        Label l = new Label();
        l.Text = text;
        l.Location = new Point(x, y);
        l.AutoSize = true;
        f.Controls.Add(l);
        return l;
    }

    public static TextBox MakeTextBox(Form f, int x, int y, int width)
    {
        TextBox t = new TextBox();
        t.Location = new Point(x, y);
        t.Width = width;
        f.Controls.Add(t);
        return t;
    }

    public static Button MakeButton(Form f, string text, int x, int y, int width, EventHandler click)
    {
        Button b = new Button();
        b.Text = text;
        b.Location = new Point(x, y);
        b.Size = new Size(width, 30);
        b.Click += click;
        f.Controls.Add(b);
        return b;
    }

    public static DataGridView MakeGrid(Form f, int x, int y, int width, int height)
    {
        DataGridView g = new DataGridView();
        g.Location = new Point(x, y);
        g.Size = new Size(width, height);
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.MultiSelect = false;
        g.RowHeadersVisible = false;
        g.BackgroundColor = Color.White;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        f.Controls.Add(g);
        return g;
    }
}
