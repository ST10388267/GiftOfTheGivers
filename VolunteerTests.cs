using FluentAssertions;

namespace GiftOfTheGivers.Tests
{
    public class VolunteerTests
    {
        [Fact]
        public void CreateVolunteer_Should_Set_All_Properties()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                Id = 1,
                Name = "John Doe",
                Skills = "Medical Aid",
                Availability = "Weekends"
            };

            // Assert
            volunteer.Id.Should().Be(1);
            volunteer.Name.Should().Be("John Doe");
            volunteer.Skills.Should().Be("Medical Aid");
            volunteer.Availability.Should().Be("Weekends");
        }

        [Fact]
        public void Volunteer_Skills_Should_Be_Changeable()
        {
            // Arrange
            var volunteer = new Volunteer
            {
                Skills = "Medical Aid"
            };

            // Act
            volunteer.Skills = "Disaster Relief";

            // Assert
            volunteer.Skills.Should().Be("Disaster Relief");
        }
    }
}
