global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Office.API;
global using AcMECloud.Office.API.Constants;
global using AcMECloud.Office.Application.Contracts.Office;
global using AcMECloud.Office.Application.Services.Office;
global using AcMECloud.Office.Infrastructure.Interfaces.Office;
global using AcMECloud.Office.Infrastructure.Models.Input.Office;
global using AcMECloud.Office.Infrastructure.Repositories.Office;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
