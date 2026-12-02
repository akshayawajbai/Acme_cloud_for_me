global using System.Data;
global using System.Globalization;
global using System.Net;
global using System.Reflection;
global using System.Text;

global using Dapper;

global using FluentValidation;

global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.AspNetCore.Authorization;
global using Microsoft.AspNetCore.Builder;
global using Microsoft.AspNetCore.Http;
global using Microsoft.AspNetCore.Mvc;
global using Microsoft.AspNetCore.Mvc.Filters;
global using Microsoft.AspNetCore.Routing;
global using Microsoft.Extensions.Configuration;
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Hosting;
global using Microsoft.Extensions.Logging;
global using Microsoft.Extensions.Options;
global using Microsoft.IdentityModel.JsonWebTokens;
global using Microsoft.IdentityModel.Tokens;
global using Microsoft.OpenApi;

global using MySqlConnector;

global using Scalar.AspNetCore;

global using AcMECloud.Core.Middlewares;
global using AcMECloud.Unified;
global using AcMECloud.Unified.Models;
global using AcMECloud.Unified.Services;

global using Serilog;
global using Serilog.Configuration;
global using Serilog.Context;
global using Serilog.Core;
global using Serilog.Events;
global using Serilog.Filters;

global using Swashbuckle.AspNetCore.Annotations;
global using Swashbuckle.AspNetCore.SwaggerGen;
global using Swashbuckle.AspNetCore.SwaggerUI;

global using static AcMECloud.Unified.Constant;
