global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Investments.API;
global using AcMECloud.Investments.API.Constants;
global using AcMECloud.Investments.Application.Contracts.Investments;
global using AcMECloud.Investments.Application.Services.Investments;
global using AcMECloud.Investments.Infrastructure.Interfaces.Investments;
global using AcMECloud.Investments.Infrastructure.Models.Input.Investments;
global using AcMECloud.Investments.Infrastructure.Repositories.Investments;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
