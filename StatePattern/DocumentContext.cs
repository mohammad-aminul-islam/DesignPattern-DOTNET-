namespace StateDesignPattern;

public class DocumentContext
{
    private readonly IStateDocument _stateDocument;

    public DocumentContext(IStateDocument stateDocument)
    {
        _stateDocument = stateDocument;
    }

    public void Approve() => _stateDocument.Approve(this);
    public void Reject() => _stateDocument.Reject(this);
    public void Sign() => _stateDocument.Sign(this);
    public void Enter() => _stateDocument.Enter(this);
}
