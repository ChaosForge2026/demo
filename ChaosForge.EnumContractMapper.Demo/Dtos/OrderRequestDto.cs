// ---------------------------------------------------------------
// Copyright (c) Fagan Ooi Wk
// ---------------------------------------------------------------

using ChaosForge.EnumContractMapper.Demo.Enums;

namespace ChaosForge.EnumContractMapper.Demo.Dtos;

public class OrderRequestDto
{
    public string CustomerName { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public Priority Priority { get; set; }
}