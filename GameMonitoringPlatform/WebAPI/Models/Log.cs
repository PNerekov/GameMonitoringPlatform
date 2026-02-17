using System;
using System.Collections.Generic;

namespace WebAPI.Models;

public partial class Log
{
    public long Id { get; set; }

    public DateTime Timestamp { get; set; }

    public string Level { get; set; } = null!;

    public string Message { get; set; } = null!;
}
