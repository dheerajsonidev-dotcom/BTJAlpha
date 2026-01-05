using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Projects;
using BTJAlpha.Domain.Entities.Project;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Products.Products;

namespace BTJAlpha.Application.Features.Projects.Command.Update;

public class UpdateProjectCommand : UpdateProjectRequest, IRequest<Result<int>>
{
}

public class UpdateProjectCommandHandler
    : IRequestHandler<UpdateProjectCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProjectCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<int>> Handle(
        UpdateProjectCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Project>();
            var project = await repo.GetByIdAsync(request.Id);

            if (project == null)
                return Result<int>.Fail("Project not found.");

            bool duplicate = await repo.Entities()
                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            if (duplicate)
                return Result<int>.Fail($"Another project with name '{request.Name}' exists.");

            project.Name = request.Name;
            project.Description = request.Description;
            project.Duration = request.Duration;
            project.StartDate = request.StartDate;
            project.CompletionDate = request.CompletionDate;
            project.IsActive = request.IsActive;

            repo.Update(project);
            await _unitOfWork.SaveAsync(ct);

            return Result<int>.Success(project.Id, "Project updated successfully.");
        }
        catch (Exception ex)
        {
            return Result<int>.Fail(ex.Message);
        }
    }
}
