using System;
using System.Collections.Generic;

namespace WebAPI.Models;

public partial class Role
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Gamer> Gamers { get; set; } = new List<Gamer>();
}
