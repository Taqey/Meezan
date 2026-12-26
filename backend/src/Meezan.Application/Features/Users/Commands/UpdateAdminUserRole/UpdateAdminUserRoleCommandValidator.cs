using FluentValidation;
using Meezan.Application.Common.Admin;

namespace Meezan.Application.Features.Users.Commands.UpdateAdminUserRole;

public sealed class UpdateAdminUserRoleCommandValidator : AbstractValidator<UpdateAdminUserRoleCommand>
{
    public UpdateAdminUserRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Role).Must(AdminPermissions.IsAssignableRole).WithMessage("Unsupported role.");
    }
}
