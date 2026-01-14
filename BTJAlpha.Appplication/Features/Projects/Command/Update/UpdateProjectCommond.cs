using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Project;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace BTJAlpha.Application.Features.Projects.Command.Update;

public class UpdateProjectCommand : UpdateProjectRequest, IRequest<Result<Guid>>

{

}

public class UpdateProjectCommandHandler

    : IRequestHandler<UpdateProjectCommand, Result<Guid>>

{

    private readonly IUnitOfWork _unitOfWork;

    public UpdateProjectCommandHandler(IUnitOfWork unitOfWork)

    {

        _unitOfWork = unitOfWork;

    }

    public async Task<Result<Guid>> Handle(

        UpdateProjectCommand request,

        CancellationToken ct)

    {

        try

        {

            var repo = _unitOfWork.Repository<Project>();

            var project = await repo.GetByIdAsync(request.Id);

            if (project == null)

                return Result<Guid>.Fail("Project not found.");

            bool duplicate = await repo.Entities()

                .AnyAsync(x => x.Name == request.Name && x.Id != request.Id, ct);

            if (duplicate)

                return Result<Guid>.Fail($"Another project with name '{request.Name}' exists.");

            project.Name = request.Name;

            project.Description = request.Description;

            project.Duration = request.Duration;

            project.StartDate = request.StartDate;

            project.CompletionDate = request.CompletionDate;

            repo.Update(project);

            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(project.Id, "Project updated successfully.");

        }

        catch (Exception ex)

        {

            return Result<Guid>.Fail(ex.Message);

        }

    }

}

