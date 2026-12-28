using UnrealBuildTool;
using System.Collections.Generic;

public class GodslayerCovenantTarget : TargetRules
{
    public GodslayerCovenantTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Game;
        DefaultBuildSettings = BuildSettingsVersion.V6;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_7;
        ExtraModuleNames.Add("GodslayerCovenant");
    }
}
