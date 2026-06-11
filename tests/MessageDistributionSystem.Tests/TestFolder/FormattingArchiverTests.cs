using MessageDistributionSystem.Models.Archivers;
using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.ValueObject;
using MessageDistributionSystem.Tests.Mocks;
using Xunit;

namespace MessageDistributionSystem.Tests.TestFolder;

public class FormattingArchiverTests
{
    [Fact]
    public void Save_Called_UseFormatter()
    {
        // arrange
        var formatter = new MockFormatter();
        var archiver = new FormattingArchiver(formatter);
        var message = new Message(new ValueText("AAAA"), new ValueText("kakoe je gavnishe, hachu domoi ili v bar"), ImportanceLevel.High);

        // act
        archiver.Save(message);

        // assert
        Assert.Equal("AAAA", formatter.Title);
        Assert.Equal("kakoe je gavnishe, hachu domoi ili v bar", formatter.Body);
    }
}