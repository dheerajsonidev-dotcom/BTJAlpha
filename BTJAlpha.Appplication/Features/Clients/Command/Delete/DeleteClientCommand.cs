
using MediatR;

public class DeleteClientCommand : IRequest<object>
{
    public int Id { get; set; }
}