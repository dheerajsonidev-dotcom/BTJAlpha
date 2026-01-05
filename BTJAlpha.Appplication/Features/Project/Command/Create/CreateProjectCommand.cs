using AutoMapper;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Projects;
using BTJAlpha.Domain.Entities.Project;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Products.Products;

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

            bool exists = await repo.Entities()
                .AnyAsync(x => x.Name == request.Name, ct);

            if (exists)
                return Result<Guid>.Fail($"Project '{request.Name}' already exists.");

            var project = _mapper.Map<Project>(request);
            project.Uid = Guid.NewGuid();
            project.IsActive = true;

            await repo.AddAsync(project);
            await _unitOfWork.SaveAsync(ct);

            return Result<Guid>.Success(project.Uid, "Project created successfully.");
        }
        catch (Exception ex)
        {
            return Result<Guid>.Fail(ex.Message);
        }
    }
}
