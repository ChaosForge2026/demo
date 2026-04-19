using System.ComponentModel;

namespace ChaosForge.EnumContractMapper.Demo.Enums;

public enum Priority
{
    [Description("Low Priority")]
    Low = 1,

    [Description("Medium Priority")]
    Medium = 2,

    [Description("High Priority")]
    High = 3,

    [Description("Critical Priority")]
    Critical = 4
}
