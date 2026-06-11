using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Addressee;

public class ImportanceFilterAddressee : IAddressee
{
    private readonly IAddressee _innerAddressee;
    private readonly ImportanceLevel _minimalImportanceLevel;

    public ImportanceFilterAddressee(IAddressee addressee, ImportanceLevel minimalImportanceLevel)
    {
        _innerAddressee = addressee;
        _minimalImportanceLevel = minimalImportanceLevel;
    }

    public void Receive(Message message)
    {
        if (message.Importance >= _minimalImportanceLevel)
            _innerAddressee.Receive(message);
    }
}