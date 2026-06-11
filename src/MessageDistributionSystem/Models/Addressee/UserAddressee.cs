using MessageDistributionSystem.Models.Messages;
using MessageDistributionSystem.Models.Users;

namespace MessageDistributionSystem.Models.Addressee;

public class UserAddressee : IAddressee
{
    private readonly User _user;

    public UserAddressee(User user)
    {
        _user = user;
    }

    public void Receive(Message message)
    {
        _user.Receive(message);
    }
}