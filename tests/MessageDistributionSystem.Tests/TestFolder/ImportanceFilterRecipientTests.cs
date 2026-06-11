using MessageDistributionSystem.Models.Addressee;
using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.ValueObject;
using MessageDistributionSystem.Tests.Mocks;
using Xunit;

namespace MessageDistributionSystem.Tests.TestFolder;

public class ImportanceFilterRecipientTests
{
    [Fact]
    public void Receive_BelowImportanceLevel_NotReachInner()
    {
        // arrange
        var innerArchiver = new MockRecipient();
        var filter = new ImportanceFilterAddressee(innerArchiver, ImportanceLevel.Medium);
        var lowImportance = new Message(new ValueText("AAAA"), new ValueText("kukariku"), ImportanceLevel.Low);

        // act
        filter.Receive(lowImportance);

        // assert
        Assert.Equal(0, innerArchiver.CallCounter);
    }
}