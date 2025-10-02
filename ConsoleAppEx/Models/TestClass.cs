
namespace ConsoleAppEx.Models
{
    public class TestClass
    {
        public static string TestExp()
        {
			try
			{
				throw new Exception();
			}
            catch (Exception ex)
            {

                ex.Data["ResponseJson"] = "{\"ClassName\":\"Bank.DAL.Exceptions.BankProviderException\",\"Message\":\"{\\\"DocumentId\\\":null,\\\"Status\\\":null,\\\"Ndoc\\\":null,\\\"Commission\\\":null,\\\"CommissionCurrency\\\":null,\\\"ErrorCode\\\":\\\"-26356\\\",\\\"ErrorType\\\":\\\"2\\\",\\\"ErrorText\\\":[{\\\"Language\\\":\\\"ru\\\",\\\"Value\\\":\\\" 4318290091728762 INSUFFICIENT FUNDS\\\"},{\\\"Language\\\":\\\"en\\\",\\\"Value\\\":\\\"For card 4318290091728762 operation error INSUFFICIENT FUNDS from processing\\\"},{\\\"Language\\\":\\\"am\\\",\\\"Value\\\":\\\"4318290091728762 քարտով գործարքի INSUFFICIENT FUNDS սխալ պրոցեսինգում\\\"}]}\",\"Data\":null,\"InnerException\":null,\"HelpURL\":null,\"StackTraceString\":\"   at Bank.BusinessLogic.Managers.TransferManager.<ExternalTransfer>d__1.MoveNext() in C:\\\\agent\\\\_work\\\\13\\\\s\\\\Bank.BusinessLogic\\\\Managers\\\\TransferManager.cs:line 0\\r\\n--- End of stack trace from previous location where exception was thrown ---\\r\\n   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()\\r\\n   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)\\r\\n   at BankAPI.Controllers.TransferController.<ExternalTransfer>d__1.MoveNext() in C:\\\\agent\\\\_work\\\\13\\\\s\\\\BankAPI\\\\Controllers\\\\TransferController.cs:line 31\\r\\n--- End of stack trace from previous location where exception was thrown ---\\r\\n   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()\\r\\n   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)\\r\\n   at System.Threading.Tasks.TaskHelpersExtensions.<CastToObject>d__1`1.MoveNext()\\r\\n--- End of stack trace from previous location where exception was thrown ---\\r\\n   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()\\r\\n   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)\\r\\n   at System.Web.Http.Controllers.ApiControllerActionInvoker.<InvokeActionAsyncCore>d__1.MoveNext()\\r\\n--- End of stack trace from previous location where exception was thrown ---\\r\\n   at System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw()\\r\\n   at System.Runtime.CompilerServices.TaskAwaiter.HandleNonSuccessAndDebuggerNotification(Task task)\\r\\n   at System.Web.Http.Filters.ActionFilterAttribute.<CallOnActionExecutedAsync>d__6.MoveNext()\",\"RemoteStackTraceString\":null,\"RemoteStackIndex\":0,\"ExceptionMethod\":\"8\\nMoveNext\\nBank.BusinessLogic, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null\\nBank.BusinessLogic.Managers.TransferManager+<ExternalTransfer>d__1\\nVoid MoveNext()\",\"HResult\":-2146233088,\"Source\":\"Bank.BusinessLogic\",\"WatsonBuckets\":null}";
                throw;
            }

			return null;
        }
    }
}
