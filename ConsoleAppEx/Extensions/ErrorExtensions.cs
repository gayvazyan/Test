using System.Text.Json;
using ConsoleAppEx.Models;

namespace ConsoleAppEx.Extensions
{
    public static class ErrorExtensions
    {
        public static bool IsBankLogicError(this Exception ex, out BaseErrorResponse? error)
        {
            error = ex.ExtractBankLogicError();
            if (error is null)
                return false;

            return true;
        }

        public static BaseErrorResponse? ExtractBankLogicError(this Exception ex)
        {
            var responseJson = ex.Data["ResponseJson"]?.ToString();

            if (string.IsNullOrEmpty(responseJson))
                return default;

            var exMessage = CommonHelper.DeserializeAnonymousType(responseJson, new { Message = default(string) })?.Message;

            if (string.IsNullOrEmpty(exMessage))
                return default;

            return JsonSerializer.Deserialize<BaseErrorResponse>(exMessage)!;
        }
    }
}
