using System;
using System.ComponentModel.DataAnnotations;

namespace PipelineLab.Data.Entities;

public class Order
{

    public int Id { get; set; }

    public int UserId { get; set; }

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null;

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
}
