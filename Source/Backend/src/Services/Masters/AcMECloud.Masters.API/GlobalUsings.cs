global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Masters.API;
global using AcMECloud.Masters.API.Constants;
global using AcMECloud.Masters.Application.Contracts.Masters;
global using AcMECloud.Masters.Application.Services.Masters;
global using AcMECloud.Masters.Infrastructure.Interfaces.Masters;
global using AcMECloud.Masters.Infrastructure.Models.Input.Masters;
global using AcMECloud.Masters.Infrastructure.Repositories.Masters;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
