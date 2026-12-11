using System;
using Microsoft.EntityFrameworkCore;

namespace PipelineLab.Models;

public class UserSummary
{

    public string Username {get; set;} = string.Empty;

    public int OrderCount {get; set;}

    [Precision(18, 2)]
    public decimal Total {get; set;}
}
