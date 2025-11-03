using Xunit;
using FluentAssertions;
using GiftOfTheGivers.ReliefSystem.Models;

namespace GiftOfTheGivers.Tests
{
    public class IncidentTests
    {
        [Fact]
        public void CreateIncident_Should_Set_All_Properties()
        {
            // Arrange
            var incident = new Incident
            {
                Id = 1,
                Title = "Flood Relief",
                Description = "Urgent flood response needed",
                Location = "Durban",
                Status = "Open"
            };

            // Assert
            incident.Id.Should().Be(1);
            incident.Title.Should().Be("Flood Relief");
            incident.Description.Should().Be("Urgent flood response needed");
            incident.Location.Should().Be("Durban");
            incident.Status.Should().Be("Open");
        }

        [Fact]
        public void Incident_Status_Should_Be_Changeable()
        {
            // Arrange
            var incident = new Incident
            {
                Status = "Open"
            };

            // Act
            incident.Status = "Closed";

            // Assert
            incident.Status.Should().Be("Closed");
        }
    }
}
