using System.Collections.Generic;
using System.ServiceModel;
using HaoticniKupidon.Common.Models;

namespace HaoticniKupidon.Common.Contracts
{
    [ServiceContract]
    public interface ICupidonService
    {
        [OperationContract]
        List<Person> GetRegisteredPersons();

        [OperationContract(IsOneWay = true)]
        void TriggerRound();
    }
}
