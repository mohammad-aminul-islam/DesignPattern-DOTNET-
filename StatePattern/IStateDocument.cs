namespace StateDesignPattern;

public interface IStateDocument
{
    string Name { get; }
    void Enter(DocumentContext context);
    void Approve(DocumentContext context);
    void Reject(DocumentContext context);
    void Sign(DocumentContext context);
    void Review(DocumentContext context);
}
