using System.ServiceModel;
using HaoticniKupidon.Common.Models;

namespace HaoticniKupidon.Common.Contracts
{
    [ServiceContract(
        CallbackContract = typeof(IPersonCallback),
        SessionMode = SessionMode.Required)]
    public interface IPersonService
    {
        [OperationContract]
        bool InitSinglePerson(Person person);

        [OperationContract(IsOneWay = true)]
        void ConfirmLetterRead();

        [OperationContract(IsOneWay = true)]
        void BlockUser(string username);
    }
}
