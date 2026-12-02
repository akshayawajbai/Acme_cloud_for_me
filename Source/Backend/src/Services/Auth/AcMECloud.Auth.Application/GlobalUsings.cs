global using System.Data.Common;
global using System.Text.RegularExpressions;

global using AcMECloud.Auth.Application.Constants;
global using AcMECloud.Auth.Application.Contracts.Access;
global using AcMECloud.Auth.Application.Contracts.Authentication;
global using AcMECloud.Auth.Application.Contracts.Profile;
global using AcMECloud.Auth.Application.Contracts.Role;
global using AcMECloud.Auth.Application.Contracts.User;
global using AcMECloud.Auth.Application.Contracts.UserRights;
global using AcMECloud.Auth.Infrastructure.Constants;
global using AcMECloud.Auth.Infrastructure.Interfaces.Access;
global using AcMECloud.Auth.Infrastructure.Interfaces.Authentication;
global using AcMECloud.Auth.Infrastructure.Interfaces.Role;
global using AcMECloud.Auth.Infrastructure.Interfaces.User;
global using AcMECloud.Auth.Infrastructure.Interfaces.UserRights;
global using AcMECloud.Auth.Infrastructure.Models.Input.Authentication;
global using AcMECloud.Auth.Infrastructure.Models.Input.Profile;
global using AcMECloud.Auth.Infrastructure.Models.Input.Role;
global using AcMECloud.Auth.Infrastructure.Models.Input.User;
global using AcMECloud.Auth.Infrastructure.Models.Input.UserRights;
global using AcMECloud.Auth.Infrastructure.Models.Output.Access;
global using AcMECloud.Auth.Infrastructure.Models.Output.Authentication;
global using AcMECloud.Auth.Infrastructure.Models.Output.Profile;
global using AcMECloud.Unified;
global using AcMECloud.Unified.Enums;
global using AcMECloud.Unified.LegacyPassword;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Models;
global using AcMECloud.Unified.Services;

global using Microsoft.Extensions.Logging;

global using MySqlConnector;
