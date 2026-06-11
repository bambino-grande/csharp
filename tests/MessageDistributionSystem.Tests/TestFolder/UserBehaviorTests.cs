using MessageDistributionSystem.Models.Addressee;
using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.Users;
using MessageDistributionSystem.Models.ValueObject;
using Xunit;

namespace MessageDistributionSystem.Tests.TestFolder;

public class UserBehaviorTests
{
    [Fact]
    public void Receive_MessageArrives_StoreAsUnread()
    {
        // arrange
        var user = new User(new ValueText("John"));
        var message = new Message(new ValueText("ZAEBALSYA"), new ValueText("NADOELO WSE,HOCHU W ARMENIU ILI W ITALIYU NA NEDELKU"), ImportanceLevel.High);

        // act
        user.Receive(message);

        // assert
        UserMessage saved = Assert.Single(user.Messages);
        Assert.Same(message, saved.Message);
        Assert.Equal(MessageStatus.Unread, saved.Status);
    }

    [Fact]
    public void MarkAsRead_Unread_ChangeToRead()
    {
        // arrange
        var user = new User(new ValueText("John"));
        var message = new Message(new ValueText("ZAEBALSYA"), new ValueText("NADOELO WSE,HOCHU W ARMENIU ILI W ITALIYU NA NEDELKU"), ImportanceLevel.High);
        user.Receive(message);

        // act
        OperationResult result = user.MarkAsRead(message);

        // assert
        Assert.IsType<OperationResult.Success>(result);
        UserMessage saved = Assert.Single(user.Messages);
        Assert.Same(message, saved.Message);
        Assert.Equal(MessageStatus.Read, saved.Status);
    }

    [Fact]
    public void MarkAsRead_AlreadyRead_ReturnsError()
    {
        // arrange
        var user = new User(new ValueText("John"));
        var message = new Message(new ValueText("ZAEBALSYA"), new ValueText("NADOELO WSE,HOCHU W ARMENIU ILI W ITALIYU NA NEDELKU"), ImportanceLevel.High);
        user.Receive(message);

        // act
        OperationResult result = user.MarkAsRead(message);
        OperationResult result2 = user.MarkAsRead(message);

        // assert
        Assert.IsType<OperationResult.MessageIsAlreadyRead>(result2);
    }

    [Fact]
    public void Receive_TwoUserRecipientsOneFilteredAndLowImportance_DeliverOnce()
    {
        // arrange
        var user1 = new User(new ValueText("khvost"));
        var filtered = new ImportanceFilterAddressee(new UserAddressee(user1), ImportanceLevel.Medium);
        var direct = new UserAddressee(user1);
        var message = new Message(new ValueText("AAAA"), new ValueText("kakoe je gavnishe, hachu domoi ili v bar"), ImportanceLevel.Low);

        // act
        filtered.Receive(message);
        direct.Receive(message);

        // assert
        var allUserMessages = user1.Messages.ToList();
        Assert.Single(allUserMessages);
        Assert.Equal(message, allUserMessages[0].Message);
    }
}