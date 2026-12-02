global using FluentValidation;

global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.DependencyInjection.Extensions;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Administration.API;
global using AcMECloud.Administration.API.Constants;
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
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
