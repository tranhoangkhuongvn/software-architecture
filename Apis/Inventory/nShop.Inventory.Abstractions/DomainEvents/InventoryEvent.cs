using MediatR;
using nShop.Core.SeedWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nShop.Inventory.Abstractions.DomainEvents
{
    public class InventoryEvent : IDomainEvent, INotification
    {
    }
}
