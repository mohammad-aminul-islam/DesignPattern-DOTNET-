namespace StateDesignPattern;

internal class DraftDocument : IStateDocument
{
    public string Name => throw new NotImplementedException();

    public void Approve(DocumentContext context)
    {
    }

    public void Enter(DocumentContext context)
    {
        throw new NotImplementedException();
    }

    public void Reject(DocumentContext context)
    {
        throw new NotImplementedException();
    }

    public void Review(DocumentContext context)
    {
        throw new NotImplementedException();
    }

    public void Sign(DocumentContext context)
    {
        throw new NotImplementedException();
    }
}
