global using System.Reflection;

global using AcMECloud.Auth.Application.Constants;
global using AcMECloud.Auth.Infrastructure.Constants;
global using AcMECloud.Auth.Application.Services.Access;
global using AcMECloud.Auth.Application.Services.Authentication;
global using AcMECloud.Auth.Application.Services.Profile;
global using AcMECloud.Auth.Application.Services.Role;
global using AcMECloud.Auth.Application.Services.User;
global using AcMECloud.Auth.Application.Services.UserRights;
global using AcMECloud.Auth.Application.Tests.Support;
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
global using AcMECloud.Auth.Infrastructure.Models.Output.Role;
global using AcMECloud.Auth.Infrastructure.Models.Output.User;
global using AcMECloud.Auth.Infrastructure.Models.Output.UserRights;
global using AcMECloud.Auth.Infrastructure.Repositories.Authentication;
global using AcMECloud.Unified;
global using AcMECloud.Unified.LegacyPassword;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Models;
global using AcMECloud.Unified.Services;

global using Microsoft.Extensions.Caching.Memory;
global using Microsoft.Extensions.Logging.Abstractions;

global using MySqlConnector;

global using Xunit;
