global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Assets.API;
global using AcMECloud.Assets.API.Constants;
global using AcMECloud.Assets.Application.Contracts.Assets;
global using AcMECloud.Assets.Application.Services.Assets;
global using AcMECloud.Assets.Infrastructure.Interfaces.Assets;
global using AcMECloud.Assets.Infrastructure.Models.Input.Assets;
global using AcMECloud.Assets.Infrastructure.Repositories.Assets;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
