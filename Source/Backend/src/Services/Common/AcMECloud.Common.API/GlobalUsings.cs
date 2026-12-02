global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Common.API;
global using AcMECloud.Common.API.Constants;
global using AcMECloud.Common.Application.Contracts.Common;
global using AcMECloud.Common.Application.Services.Common;
global using AcMECloud.Common.Infrastructure.Interfaces.Common;
global using AcMECloud.Common.Infrastructure.Models.Input.Common;
global using AcMECloud.Common.Infrastructure.Repositories.Common;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
