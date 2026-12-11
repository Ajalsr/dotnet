using System;
using System.Diagnostics;

namespace PipelineLab.Data.Entities;

public class User
{
  
  public int Id {get; set;} 

  public string Username {get; set;} = string.Empty;

  public string PasswordHash {get;set;} = string.Empty;

  public string Role {get; set;} = string.Empty;

  public bool CanApprove {get; set;} = false ;

  public List<Order> Orders {get; set;} = new();
}
