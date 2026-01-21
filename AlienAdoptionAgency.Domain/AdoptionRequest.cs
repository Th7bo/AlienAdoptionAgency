using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AlienAdoptionAgency.Domain
{
    public class AdoptionRequest
    {
        public AdoptionRequest()
        {
            // A new request gets the current datetime as RequestDate
            RequestDate = DateTime.UtcNow;

            ApplicantName = string.Empty;
            ApplicantEmail = string.Empty;
            ReasonForAdoption = string.Empty;
        }

        private DateTime _requestDate;

        public DateTime RequestDate
        {
            get => _requestDate;
            set
            {
                if (value < new DateTime(1990, 1, 1))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(RequestDate),
                        "Request date cannot be earlier than 1990"
                    );
                }

                _requestDate = value;
            }
        }


        public int AdoptionRequestId { get; set; }

        [Required]
        public string ApplicantName { get; set; }
        public string ApplicantEmail { get; set; }

        [MinLength(20)]
        public string ReasonForAdoption { get; set; }
        public int AlienId { get; set; }
        /* Do NOT remove the JsonIgnore attribute */
        [JsonIgnore] 
        public Alien? Alien { get; set; }

    }
}
