global using System.Reflection;

global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;

global using AcMECloud.Core;
global using AcMECloud.Administration.API.Controllers.Ticket;
global using AcMECloud.Administration.API.Tests.Support;
global using AcMECloud.Administration.API.Validators.Ticket;
global using AcMECloud.Administration.Application.Constants;
global using AcMECloud.Administration.Application.Contracts.Access;
global using AcMECloud.Administration.Application.Contracts.Ticket;
global using AcMECloud.Administration.Application.Services.Access;
global using AcMECloud.Administration.Application.Services.Ticket;
global using AcMECloud.Administration.Infrastructure.Constants;
global using AcMECloud.Administration.Infrastructure.Interfaces.Access;
global using AcMECloud.Administration.Infrastructure.Interfaces.Ticket;
global using AcMECloud.Administration.Infrastructure.Models.Input.Ticket;
global using AcMECloud.Administration.Infrastructure.Repositories.Access;
global using AcMECloud.Administration.Infrastructure.Repositories.Ticket;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;

global using Xunit;

global using static AcMECloud.Unified.Constant;
