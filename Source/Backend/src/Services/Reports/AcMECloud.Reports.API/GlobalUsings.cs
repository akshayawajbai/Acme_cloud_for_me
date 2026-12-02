global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Reports.API;
global using AcMECloud.Reports.API.Constants;
global using AcMECloud.Reports.Application.Contracts.Reports;
global using AcMECloud.Reports.Application.Services.Reports;
global using AcMECloud.Reports.Infrastructure.Interfaces.Reports;
global using AcMECloud.Reports.Infrastructure.Models.Input.Reports;
global using AcMECloud.Reports.Infrastructure.Repositories.Reports;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
