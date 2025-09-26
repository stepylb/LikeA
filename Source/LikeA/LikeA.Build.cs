// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class LikeA : ModuleRules
{
	public LikeA(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"LikeA",
			"LikeA/Variant_Platforming",
			"LikeA/Variant_Platforming/Animation",
			"LikeA/Variant_Combat",
			"LikeA/Variant_Combat/AI",
			"LikeA/Variant_Combat/Animation",
			"LikeA/Variant_Combat/Gameplay",
			"LikeA/Variant_Combat/Interfaces",
			"LikeA/Variant_Combat/UI",
			"LikeA/Variant_SideScrolling",
			"LikeA/Variant_SideScrolling/AI",
			"LikeA/Variant_SideScrolling/Gameplay",
			"LikeA/Variant_SideScrolling/Interfaces",
			"LikeA/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
