using System.Runtime.Serialization;

namespace HaoticniKupidon.Common.Models
{
    [DataContract]
    public class Person
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string City { get; set; }

        [DataMember]
        public int Age { get; set; }

        [DataMember]
        public string PhoneNumber { get; set; }
    }
}
