// ---------------------------------------------------------------
// Copyright (c) Fagan Ooi Wk
// ---------------------------------------------------------------

using ChaosForge.EnumContractMapper.Demo.Dtos;
using ChaosForge.EnumContractMapper.Demo.Entities;

namespace ChaosForge.EnumContractMapper.Demo.Extensions;

public static class OrderEntityExtension
{
    public static OrderResponseDto ToResponseDto(this Order order)
    {
        return new OrderResponseDto()
        {
            Id = order.Id,
            CustomerName = order.CustomerName,
            Status = order.Status,
            Priority = order.Priority,
            CreatedAt = order.CreatedAt
        };
    }

    public static Order ToOrder(this OrderRequestDto orderRequestDto)
    {
        return new Order()
        {
            CustomerName = orderRequestDto.CustomerName,
            Status = orderRequestDto.Status,
            Priority = orderRequestDto.Priority
        };
    }
}