using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Addressee;

public interface IAddressee
{
    void Receive(Message message);
}