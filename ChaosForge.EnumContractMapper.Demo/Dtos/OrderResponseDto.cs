// ---------------------------------------------------------------
// Copyright (c) Fagan Ooi Wk
// ---------------------------------------------------------------

using ChaosForge.EnumContractMapper.Demo.Enums;

namespace ChaosForge.EnumContractMapper.Demo.Dtos;

public class OrderResponseDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }

    [EnumDescription]
    public Priority Priority { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}