namespace AcMECloud.Auth.API.Validators.UserRights
{
    /// <summary>
    /// FluentValidation validator for RoleRightsDTO (UserRights/SaveRightsByRole): a positive role identifier; a list of access levels that is
    /// present, holds at most UserRightsLimits.MaxRightsPerSave items, each with a positive menu identifier (none twice) and a level of 0 (Deny),
    /// 1 (Read Only) or 2 (Read/Write); and a list of activity identifiers that is present, holds at most UserRightsLimits.MaxRightsPerSave items,
    /// each positive, none twice. Whether each menu and activity exists, a module is not Read Only and an activity's page is at Read/Write is the
    /// service's check (422).
    /// </summary>
    public class RoleRightsDTOValidator: AbstractValidator<RoleRightsDTO>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RoleRightsDTOValidator"/> class with the save rules.
        /// </summary>
        public RoleRightsDTOValidator()
        {
            RuleFor(input => input.RoleId).GreaterThan(0).WithMessage(AuthMessages.RoleIdInvalid);
            RuleFor(input => input.Menus).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage(UserManagementMessages.MenusRequired)
                .Must(menus => menus.Count <= UserRightsLimits.MaxRightsPerSave).WithMessage(UserManagementMessages.MenusTooMany)
                .Must(menus => menus.Select(menu => menu.MenuId).Distinct().Count() == menus.Count).WithMessage(UserManagementMessages.MenuDuplicate);
            RuleForEach(input => input.Menus).ChildRules(menu =>
            {
                menu.RuleFor(item => item.MenuId).GreaterThan(0).WithMessage(UserManagementMessages.MenuIdInvalid);
                menu.RuleFor(item => item.AccessLevel).InclusiveBetween(AcmeMenuCodes.AccessDeny, AcmeMenuCodes.AccessReadWrite).WithMessage(UserManagementMessages.AccessLevelOutOfRange);
            });
            RuleFor(input => input.MenuRightIds).Cascade(CascadeMode.Stop)
                .NotNull().WithMessage(UserManagementMessages.RightsRequired)
                .Must(ids => ids.Count <= UserRightsLimits.MaxRightsPerSave).WithMessage(UserManagementMessages.RightsTooMany)
                .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage(UserManagementMessages.MenuRightDuplicate);
            RuleForEach(input => input.MenuRightIds).GreaterThan(0).WithMessage(UserManagementMessages.MenuRightIdInvalid);
        }
    }
}
