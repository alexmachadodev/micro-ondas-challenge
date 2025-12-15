global using System.Text;
global using System.Net;
global using System.Text.Json;

global using FluentValidation;
global using MediatR;
global using Serilog;

global using Microondas.Application.Features.Aquecimento.Commands;
global using Microondas.Application.Features.Autenticacao.Commands;
global using Microondas.Application.Features.Programas.Commands;
global using Microondas.Application.Features.Programas.Queries;
global using Microondas.API.Endpoints;
global using Microondas.Application.Common.Exceptions;
global using Microondas.Infrastructure;
global using Microsoft.OpenApi.Models;
global using Microsoft.AspNetCore.Authentication.JwtBearer;
global using Microsoft.IdentityModel.Tokens;
global using Microondas.Application.Common.Behaviors;
global using Microondas.API.Common.Errors;
global using Microondas.API.Configuration;