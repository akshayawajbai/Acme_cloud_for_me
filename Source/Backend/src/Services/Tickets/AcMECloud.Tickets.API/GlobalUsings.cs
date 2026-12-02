global using FluentValidation;

global using Microsoft.AspNetCore.Mvc;
global using Microsoft.EntityFrameworkCore;
global using Microsoft.Extensions.Options;

global using AcMECloud.Core;
global using AcMECloud.Core.Extension;
global using AcMECloud.Tickets.API;
global using AcMECloud.Tickets.API.Constants;
global using AcMECloud.Tickets.Application.Contracts.Tickets;
global using AcMECloud.Tickets.Application.Services.Tickets;
global using AcMECloud.Tickets.Infrastructure.Interfaces.Tickets;
global using AcMECloud.Tickets.Infrastructure.Models.Input.Tickets;
global using AcMECloud.Tickets.Infrastructure.Repositories.Tickets;
global using AcMECloud.Persistence.Entities.Data;
global using AcMECloud.Persistence.Handlers;
global using AcMECloud.Unified;
global using AcMECloud.Unified.MailService;
global using AcMECloud.Unified.Services;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;

global using static AcMECloud.Unified.Constant;
