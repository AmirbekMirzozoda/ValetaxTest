using System.ComponentModel.DataAnnotations;
using Domain.Common.Interfaces;

namespace Domain.Common.AbstractClasses;

public abstract class EntityBase : IEntity
{
    [Key] public long Id { get; set; }
}