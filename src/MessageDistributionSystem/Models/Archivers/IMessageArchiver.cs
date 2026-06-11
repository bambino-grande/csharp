using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Archivers;

public interface IMessageArchiver
{
    void Save(Message message);
}