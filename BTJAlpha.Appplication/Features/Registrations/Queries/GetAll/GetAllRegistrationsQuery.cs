using AutoMapper;
using BTJAlpha.Application.Extensions;
using BTJAlpha.Application.Interfaces.Persistence;
using BTJAlpha.Application.Requests.Common;
using BTJAlpha.Application.Responses.Registrations;
using BTJAlpha.Domain.Entities.Registrations;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BTJAlpha.Application.Features.Registrations.Queries.GetAll
{
    public class GetAllRegistrationsQuery
        : PagedRequest, IRequest<Result<PaginatedResult<TraineeRegistrationResponse>>>
    {
        public string? Search { get; set; }
    }

    public class GetAllRegistrationsQueryHandler
        : IRequestHandler<
            GetAllRegistrationsQuery,
            Result<PaginatedResult<TraineeRegistrationResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllRegistrationsQueryHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<PaginatedResult<TraineeRegistrationResponse>>> Handle(
            GetAllRegistrationsQuery request,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1️⃣ Base query (NO ORDERING HERE)
                var query = _unitOfWork
                    .Repository<TraineeRegistration>()
                    .Entities()
                    .Include(x => x.Address)
                    .Where(x => !x.IsDeleted);

                // 2️⃣ Search
                if (!string.IsNullOrWhiteSpace(request.Search))
                {
                    var search = $"%{request.Search}%";

                    query = query.Where(x =>
                        EF.Functions.Like(x.StudentName, search) ||
                        EF.Functions.Like(x.CollegeName, search) ||
                        EF.Functions.Like(x.Stream, search) ||
                        EF.Functions.Like(x.Course, search));
                }

                // 3️⃣ Ordering (ALWAYS LAST)
                query = query.OrderByDescending(x => x.CreatedOn);

                // 4️⃣ Pagination
                var pagedResult = await query.ToPaginatedListAsync(
                    request.PageNumber,
                    request.PageSize);

                // 5️⃣ Mapping
                var mapped = _mapper
                    .Map<PaginatedResult<TraineeRegistrationResponse>>(pagedResult);

                return Result<PaginatedResult<TraineeRegistrationResponse>>
                    .Success(mapped);
            }
            catch (Exception ex)
            {
                return Result<PaginatedResult<TraineeRegistrationResponse>>
                    .Fail(ex.Message);
            }
        }
    }
}
