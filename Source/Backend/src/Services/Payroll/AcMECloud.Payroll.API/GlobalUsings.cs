global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Payroll.API;
global using AcMECloud.Payroll.API.Constants;
global using AcMECloud.Payroll.Application.Contracts.Payroll;
global using AcMECloud.Payroll.Application.Services.Payroll;
global using AcMECloud.Payroll.Infrastructure.Interfaces.Payroll;
global using AcMECloud.Payroll.Infrastructure.Models.Input.Payroll;
global using AcMECloud.Payroll.Infrastructure.Repositories.Payroll;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
