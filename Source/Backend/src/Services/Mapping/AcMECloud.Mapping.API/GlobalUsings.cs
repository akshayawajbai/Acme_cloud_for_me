global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Mapping.API;
global using AcMECloud.Mapping.API.Constants;
global using AcMECloud.Mapping.Application.Contracts.Mapping;
global using AcMECloud.Mapping.Application.Services.Mapping;
global using AcMECloud.Mapping.Infrastructure.Interfaces.Mapping;
global using AcMECloud.Mapping.Infrastructure.Models.Input.Mapping;
global using AcMECloud.Mapping.Infrastructure.Repositories.Mapping;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
