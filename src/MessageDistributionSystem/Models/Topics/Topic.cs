using MessageDistributionSystem.Models.Addressee;
using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.ValueObject;

namespace MessageDistributionSystem.Models.Topics;

public class Topic
{
    public string Name { get; }

    private readonly List<IAddressee> _addressees;

    public Topic(ValueText name)
    {
        Name = name.Value;
        _addressees = new List<IAddressee>();
    }

    public void AddAddressee(IAddressee addressee)
    {
        _addressees.Add(addressee);
    }

    public void RemoveAddressee(IAddressee addressee)
    {
        _addressees.Remove(addressee);
    }

    public void Send(Message message)
    {
        foreach (IAddressee addressee in _addressees)
            addressee.Receive(message);
    }
}