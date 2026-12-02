global using System.Data;
global using System.Globalization;
global using System.Text.Json.Serialization;

global using AcMECloud.Auth.Infrastructure.Constants;
global using AcMECloud.Auth.Infrastructure.Interfaces.Access;
global using AcMECloud.Auth.Infrastructure.Interfaces.Authentication;
global using AcMECloud.Auth.Infrastructure.Interfaces.Role;
global using AcMECloud.Auth.Infrastructure.Interfaces.User;
global using AcMECloud.Auth.Infrastructure.Interfaces.UserRights;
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
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Persistence.HeadOffice;
global using AcMECloud.Unified;
global using AcMECloud.Unified.Enums;
global using AcMECloud.Unified.Models;

global using Dapper;

global using Microsoft.Extensions.Caching.Memory;
