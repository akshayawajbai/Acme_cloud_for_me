global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Finance.API;
global using AcMECloud.Finance.API.Constants;
global using AcMECloud.Finance.Application.Contracts.Finance;
global using AcMECloud.Finance.Application.Services.Finance;
global using AcMECloud.Finance.Infrastructure.Interfaces.Finance;
global using AcMECloud.Finance.Infrastructure.Models.Input.Finance;
global using AcMECloud.Finance.Infrastructure.Repositories.Finance;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
