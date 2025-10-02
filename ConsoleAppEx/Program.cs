using ConsoleAppEx.Enums;

public class Program
{
    public static void Main()
    {

        //string cardNumber = "1234567812345678";
        //string maskedCard = cardNumber.MaskCardNumber(1, 1, 'u');

        //Console.WriteLine(maskedCard); // Output: 1234xxxxxxxx5678


        int input = 6;
        var flags = GetTransactionStatusFlags(input);

        Console.WriteLine(string.Join(", ", flags));


        Console.ReadKey();

    }

    public static List<string> GetTransactionStatusFlags(int value)
    {
        var result = new List<string>();

        foreach (TransactionStatus status in Enum.GetValues(typeof(TransactionStatus)))
        {
            if (status != 0 && (value & (int)status) == (int)status)
            {
                result.Add(((int)status).ToString());
            }
        }

        return result;
    }


}
