using System;
using System.Collections.Generic;

namespace TranVanTung_231230954.Models.Entity;

public partial class TblAccount
{
    public int Uid { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }
}
