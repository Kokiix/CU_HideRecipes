using System.Collections.Generic;
using HarmonyLib;

namespace RecipeHider.Patches;

[HarmonyPatch(typeof(PlayerCamera), nameof(PlayerCamera.HandleInput))]
public static class DisableCraftingMenuRightClick
{
    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var openCraftScreen = AccessTools.Method(typeof(PlayerCamera), nameof(PlayerCamera.OpenCraftScreen));

        // assumes first use of "woundview" appears after the relevant OpenCraftScreen
        return new CodeMatcher(instructions)
            .SearchForward(instr => instr.OperandIs("woundview"))
            .SearchBack(instr => instr.Calls(openCraftScreen))
            .Advance(-1)
            .RemoveInstructions(2)
            .InstructionEnumeration();
    }
}