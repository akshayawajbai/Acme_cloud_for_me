global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Budget.API;
global using AcMECloud.Budget.API.Constants;
global using AcMECloud.Budget.Application.Contracts.Budget;
global using AcMECloud.Budget.Application.Services.Budget;
global using AcMECloud.Budget.Infrastructure.Interfaces.Budget;
global using AcMECloud.Budget.Infrastructure.Models.Input.Budget;
global using AcMECloud.Budget.Infrastructure.Repositories.Budget;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
