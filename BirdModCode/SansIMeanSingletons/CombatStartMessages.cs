using BaseLib.Abstracts;
using BaseLib.Audio;
using BirdMod.BirdModCode.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Monsters;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Random;

namespace BirdMod.BirdModCode.SansIMeanSingletons;

public class CombatStartMessages() : CustomSingletonModel(HookType.Combat)
{
    public static string Encounter = "";

    public static int EncNum = 0;
    
    
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!BirdModConfig.ChattyBird) { MainFile.Logger.Info("[BIRDMOD] Skipping bird talking, user has it set to false. what a shame..."); return; }
        if (combatState.RoundNumber > 1 || (int)side != 1) return;
        if (combatState.Encounter == null) return;
        var player = combatState.Players.FirstOrDefault(p => p.Character is Character.BirdMod);
        if (player == null) return;
        var text = new LocString("battle", "BIRDMOD-" + combatState.Encounter.Id.Entry);
        

        if (Encounter == combatState.Encounter.Id.Entry)
        {
            var rng = Rng.Chaotic.NextInt(1, 4);
            if (EncNum is 1 or 7)
                rng = 1;
            
            text = new LocString("battle", "BIRDMOD-r" + EncNum + "." + rng);
            EncNum++;
            if (EncNum > 7)
                EncNum = 7;
        }
        else
        {
            Encounter = combatState.Encounter.Id.Entry;
            EncNum = 0;
        }
        
        
        var flag = text.GetRawText() == "[outline_size=8][outline_color=white][color=#000000]Placeholder.[/color][/outline_color][/outline_size]";
        if (text.Exists() && !flag)
        {
            TalkCmd.Play(text, player.Creature, VfxColor.White, VfxDuration.VeryLong);
            ModAudio.PlaySound(new ModSound("res://BirdMod/sounds/squeak.mp3"), 0f, 2f, 0.1f, 1f);
        }
    }
}