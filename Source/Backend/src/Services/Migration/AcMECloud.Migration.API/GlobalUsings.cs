global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Migration.API;
global using AcMECloud.Migration.API.Constants;
global using AcMECloud.Migration.Application.Contracts.Migration;
global using AcMECloud.Migration.Application.Services.Migration;
global using AcMECloud.Migration.Infrastructure.Interfaces.Migration;
global using AcMECloud.Migration.Infrastructure.Models.Input.Migration;
global using AcMECloud.Migration.Infrastructure.Repositories.Migration;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
