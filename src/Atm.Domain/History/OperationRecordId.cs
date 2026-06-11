namespace Atm.Domain.History;

public readonly record struct OperationRecordId(Guid Value)
{
    public static readonly OperationRecordId Default = new(default);
}
