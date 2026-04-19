// ---------------------------------------------------------------
// Copyright (c) Fagan Ooi Wk
// ---------------------------------------------------------------

using ChaosForge.EnumContractMapper.Demo.Enums;

namespace ChaosForge.EnumContractMapper.Demo.Dtos;

public class EnumOrderStatusResponseDto
{
    public OrderStatus StatusId { get; set; }

    public string Value { get; set; }

    public string Description { get; set; }
}