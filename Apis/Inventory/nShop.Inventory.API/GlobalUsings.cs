global using FluentValidation;
global using MediatR;
global using Microsoft.Extensions.DependencyInjection;
global using nShop.Core.IntegrationEvent;
global using nShop.Core.SeedWork;
global using nShop.Core.SeedWork.Results;
global using nShop.Infrastructure.EventBus.Kafka;
global using nShop.Inventory.Abstractions.DomainEvents;
global using nShop.Inventory.Abstractions.Entities;
global using nShop.Inventory.Abstractions.IntegrationEvents;
global using nShop.Inventory.API.Handlers;
global using nShop.Inventory.Repository;
global using nShop.Inventory.Repository.MongDb;
global using nShop.Shared;
global using AutoMapper;

