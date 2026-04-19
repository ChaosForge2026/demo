// ---------------------------------------------------------------
// Copyright (c) Fagan Ooi Wk
// ---------------------------------------------------------------

using ChaosForge.EnumContractMapper.Demo.Enums;

namespace ChaosForge.EnumContractMapper.Demo.Dtos;

public class EnumPriorityStatusResponseDto
{
    public Priority PriorityId { get; set; }

    public string ToStringValue { get; set; }
    
    public string EnumDescription { get; set; }

    [EnumDescription]
    public Priority Description { get; set; }
}