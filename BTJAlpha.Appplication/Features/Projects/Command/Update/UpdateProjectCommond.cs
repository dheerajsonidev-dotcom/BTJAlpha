using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Project;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Domain.Enums;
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
    private readonly IMapper _mapper;

    public UpdateProjectCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)

    {

        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(

        UpdateProjectCommand request,

        CancellationToken ct)

    {

        try

        {

            var repo = _unitOfWork.Repository<Project>();

            // 1. Fetch the project
            var project = await repo.GetByIdAsync(request.Id);
            if (project == null)
                return await Result<Guid>.FailAsync("Project not found.");

            // 2. Duplicate Check
            // Ensure the new name isn't already used by another project for the same client
            bool nameExists = await repo.Entities().AnyAsync(x =>
                x.Id != request.Id &&
                x.ClientId == request.ClientId &&
                x.Name.ToLower() == request.Name.ToLower(), ct);

            if (nameExists)
                return await Result<Guid>.FailAsync($"Another project named '{request.Name}' already exists for this client.");

            // 3. AutoMapper Sync
            // This maps Name, Description, StartDate, EstimatedCompletionDate, TotalContractValue, and BillingType
            _mapper.Map(request, project);

            // 4. Manual Logic for Status and Completion Date
            // We handle this manually to ensure ActualCompletionDate is managed correctly
            project.Status = request.Status;

            if (request.Status == ProjectStatus.Completed)
            {
                // Only set if it wasn't already set, or if you want to refresh it
                project.ActualCompletionDate ??= DateTime.UtcNow;
            }
            else
            {
                // Reset completion date if the project is reopened
                project.ActualCompletionDate = null;
            }

            // 5. Save Changes
             repo.Update(project);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(project.Id, "Project updated successfully.");
        }

        catch (Exception ex)

        {

            return Result<Guid>.Fail(ex.Message);

        }

    }

}

