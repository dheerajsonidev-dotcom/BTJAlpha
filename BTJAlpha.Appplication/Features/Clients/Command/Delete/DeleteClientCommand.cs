
using MediatR;

public class DeleteClientCommand : IRequest<object>
{
    public Guid Id { get; set; }
}