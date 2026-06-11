using MessageDistributionSystem.Models.Addressee;
using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.ValueObject;
using MessageDistributionSystem.Tests.Mocks;
using Xunit;

namespace MessageDistributionSystem.Tests.TestFolder;

public class LoggingRecipientTests
{
    [Fact]
    public void Receive_LoggingDecoratorUsed_LogAndForward()
    {
        // arrange
        var logger = new MockLogger();
        var innerArchiver = new MockRecipient();
        var logging = new LoggingAddressee(logger, innerArchiver);

        // act
        var message = new Message(new ValueText("AAAA"), new ValueText("kakoe je gavnishe, hachu domoi ili v bar"), ImportanceLevel.High);
        logging.Receive(message);

        // assert
        Assert.Equal(1, innerArchiver.CallCounter);
    }
}