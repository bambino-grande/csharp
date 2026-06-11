using MessageDistributionSystem.Models.Messages;

namespace MessageDistributionSystem.Models.Addressee;

public sealed class GroupAddressee : IAddressee
{
    private readonly IReadOnlyCollection<IAddressee> _addressees;

    public GroupAddressee(IEnumerable<IAddressee> addressees)
    {
        var addresseesList = addressees.ToList();

        if (addresseesList.Count == 0)
            throw new ArgumentException("GroupAddressee must have at least one Addressee");

        _addressees = addresseesList;
    }

    public void Receive(Message message)
    {
        foreach (IAddressee addressee in _addressees)
            addressee.Receive(message);
    }
}