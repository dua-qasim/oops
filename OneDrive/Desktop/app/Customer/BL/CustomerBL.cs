namespace PerfumeSystem;

public class CustomerBL
{
    public static bool IsValidPhone(string phone)
    {
        if (phone.Length != 11)
            return false;

        foreach (char ch in phone)
        {
            if (!char.IsDigit(ch))
                return false;
        }
        return true;
    }

    public static List<Customer> SortByName(List<Customer> list)
    {
        Customer[] arr = list.ToArray();

        for (int i = 0; i < arr.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < arr.Length; j++)
            {
                if (string.Compare(arr[j].Name, arr[min].Name) < 0)
                    min = j;
            }

            Customer temp = arr[i];
            arr[i] = arr[min];
            arr[min] = temp;
        }

        return new List<Customer>(arr);
    }
}
