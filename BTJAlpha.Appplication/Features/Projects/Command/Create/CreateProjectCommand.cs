using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Project;
using BTJAlpha.Domain.Entities.Clients;
using BTJAlpha.Domain.Entities.Projects;
using BTJAlpha.Domain.Enums;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Projects.Command.Create;

public class CreateProjectCommand : CreateProjectRequest, IRequest<Result<Guid>>
{
}

public class CreateProjectCommandHandler
    : IRequestHandler<CreateProjectCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CreateProjectCommandHandler(
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<Guid>> Handle(
        CreateProjectCommand request,
        CancellationToken ct)
    {
        try
        {
            var repo = _unitOfWork.Repository<Project>();

            // 1. Unique Check (Per Client)
            bool exists = await repo.Entities()
                .AnyAsync(x => x.Name.ToLower() == request.Name.ToLower() && x.ClientId == request.ClientId, ct);
            if (exists) return await Result<Guid>.FailAsync("This client already has a project with this name.");

            // 2. Mapping
            var project = _mapper.Map<Project>(request);
            project.Status = ProjectStatus.InProgress; // Default status

            await repo.AddAsync(project, ct);
            await _unitOfWork.SaveAsync(ct);

            return await Result<Guid>.SuccessAsync(project.Id, "Project initialized successfully.");
        }
        catch (Exception ex)
        {
            return await Result<Guid>.FailAsync(ex.InnerException?.Message ?? ex.Message);
        }
    }
}
