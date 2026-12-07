namespace PerfumeSystem;

public class PerfumeBL
{
    public static bool HasStock(Perfume p, int qty)
    {
        return p.Quantity >= qty;
    }

    public static int GetBill(Perfume p, int qty)
    {
        return p.Price * qty;
    }

    public static List<Perfume> SortByName(List<Perfume> list)
    {
        Perfume[] arr = list.ToArray();

        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - i - 1; j++)
            {
                if (string.Compare(arr[j].Name, arr[j + 1].Name) > 0)
                {
                    Perfume temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }

        return new List<Perfume>(arr);
    }
}
