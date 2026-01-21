using AlienAdoptionAgency.Domain;


namespace AlienAdoptionAgency.Tests
{
    [TestFixture]
    public class AdoptionRequestTests
    {
        [Test]
        public void RequestDate_Setter_ValueIsBefore1990_ShouldThrowArgumentOutOfRangeException()
        { 
            // Arrange
            var adoptionRequest = new AdoptionRequest();
            var invalidDate = new DateTime(1989, 12, 31);
            // Act & Assert
            
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                adoptionRequest.RequestDate = invalidDate;
            });
        }
    }
}