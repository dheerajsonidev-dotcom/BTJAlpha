using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Shared.Wrapper;
using MediatR;

namespace BTJAlpha.Application.Features.Projects.Command.Delete;

public class DeleteProjectCommand : IRequest<Result<Guid>>
{
    public Guid Id { get; set; }

    public DeleteProjectCommand(Guid id)
    {
        Id = id;
    }
}

public class DeleteProjectCommandHandler
    : IRequestHandler<DeleteProjectCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProjectCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Guid>> Handle(
        DeleteProjectCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Project>();
            var project = await repo.GetByIdAsync(request.Id);

            if (project == null)
                return Result<Guid>.Fail("Project not found.");

            // 🔥 Soft delete (recommended)
            repo.Delete(project);

            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(
                project.Id,
                "Project deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
