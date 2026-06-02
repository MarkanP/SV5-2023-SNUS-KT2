using System.Runtime.Serialization;

namespace HaoticniKupidon.Common.Models
{
    [DataContract]
    public class LoveLetter
    {
        [DataMember]
        public Person Sender { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public bool ShowPhone { get; set; }
    }
}
