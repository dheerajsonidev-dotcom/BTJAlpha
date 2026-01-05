using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Domain.Entities.Project;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using BTJAlpha.Application.Interfaces.Persistence;

namespace BTJAlpha.Application.Features.Projects.Command.Delete;

public class DeleteProjectCommand : IRequest<Result<int>>
{
    public int Id { get; set; }

    public DeleteProjectCommand(int id)
    {
        Id = id;
    }
}

public class DeleteProjectCommandHandler
    : IRequestHandler<DeleteProjectCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteProjectCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        DeleteProjectCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Project>();
            var project = await repo.GetByIdAsync(request.Id);

            if (project == null)
                return Result<int>.Fail("Project not found.");

            // 🔥 Soft delete (recommended)
            repo.Delete(project);

            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(
                project.Id,
                "Project deleted successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
