using MessageDistributionSystem.Models.Addressee;
using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Tests.Mocks;

public sealed class MockRecipient : IAddressee
{
    public int CallCounter { get; private set; }

    public void Receive(Message message)
    {
        CallCounter++;
    }
}