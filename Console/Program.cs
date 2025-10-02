using Console.Models;
using System.Text.Json;

public class Program
{
    public static void Main()
    {
        string jsonContractDefaults = "{\"ProductType\":1,\"ProductId\":903,\"LoanSource\":0,\"LoanDestination\":75,\"ContractType\":1,\"Branch\":\"000\",\"PeriodKind\":2,\"Region\":1,\"Target\":3,\"AttractType\":10,\"ProcessType\":0,\"Owner\":\"9ZZ0\"}";

        var setContractRequest = JsonSerializer.Deserialize<SetContractRequestWrapper>(jsonContractDefaults);

    }

}
