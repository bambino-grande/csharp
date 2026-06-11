using MessageDistributionSystem.Models.Archivers;
using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Addressee;

public class ArchiverAddressee : IAddressee
{
    private readonly IMessageArchiver _archiver;

    public ArchiverAddressee(IMessageArchiver archiver)
    {
        _archiver = archiver;
    }

    public void Receive(Message message)
    {
        _archiver.Save(message);
    }
}