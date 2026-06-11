using MessageDistributionSystem.Models.Formatters;
using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Archivers;

public sealed class FormattingArchiver : IMessageArchiver
{
    private readonly IFormatter _formatter;

    public FormattingArchiver(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void Save(Message message)
    {
        _formatter.WriteTitle(message.Title);
        _formatter.WriteBody(message.Body);
    }
}