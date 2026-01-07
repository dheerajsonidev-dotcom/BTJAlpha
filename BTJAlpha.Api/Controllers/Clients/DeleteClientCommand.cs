using MediatR;

internal class DeleteClientCommand : IRequest<object>
{
    public int Id { get; set; }
}