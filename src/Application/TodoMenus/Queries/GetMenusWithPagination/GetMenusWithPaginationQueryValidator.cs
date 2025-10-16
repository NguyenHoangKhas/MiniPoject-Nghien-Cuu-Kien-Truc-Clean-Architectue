using FluentValidation;

namespace MyProject.Application.DodoMenus.Queries.GetMenusWithPagination
{
    public class GetMenusWithPaginationQueryValidator : AbstractValidator<GetMenusWithPaginationQuery>
    {
        public GetMenusWithPaginationQueryValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("PageNumber phải >= 1");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize phải từ 1–100");
        }
    }
}
