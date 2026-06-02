using System.ServiceModel;
using HaoticniKupidon.Common.Models;

namespace HaoticniKupidon.Common.Contracts
{
    [ServiceContract]
    public interface IPersonCallback
    {
        [OperationContract(IsOneWay = true)]
        void ReceiveLetter(LoveLetter letter);
    }
}
