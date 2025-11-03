using Xunit;
using FluentAssertions;
using GiftOfTheGivers.ReliefSystem.Models;

namespace GiftOfTheGivers.Tests
{
    public class DonationTests
    {
        [Fact]
        public void CreateDonation_Should_Set_All_Properties()
        {
            // Arrange
            var donation = new Donation
            {
                Id = 1,
                ItemName = "Water Bottles",
                Type = "Food",
                Quantity = 100,
                Unit = "Units",
                Status = "Pledged"
            };

            // Assert
            donation.Id.Should().Be(1);
            donation.ItemName.Should().Be("Water Bottles");
            donation.Type.Should().Be("Food");
            donation.Quantity.Should().Be(100);
            donation.Unit.Should().Be("Units");
            donation.Status.Should().Be("Pledged");
        }

        [Fact]
        public void Donation_Status_Should_Be_Changeable()
        {
            // Arrange
            var donation = new Donation
            {
                Status = "Pledged"
            };

            // Act
            donation.Status = "Received";

            // Assert
            donation.Status.Should().Be("Received");
        }
    }
}
