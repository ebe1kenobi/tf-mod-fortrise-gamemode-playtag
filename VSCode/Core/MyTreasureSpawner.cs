using System;
using System.Collections.Generic;
using FortRise;
using HarmonyLib;
using Microsoft.Xna.Framework;
using MonoMod.Utils;
using TowerFall;

namespace TFModFortRiseGameModePlaytag
{
  public class MyTreasureSpawner : IHookable
  {
    public static List<Pickups> listPickupArrow = new List<Pickups>();
    public static List<Pickups> listPickupReplacement = new List<Pickups>();

    public static void Load(IHarmony harmony)
    {
      harmony.Patch(
          AccessTools.DeclaredConstructor(typeof(TreasureSpawner), [typeof(Session), typeof(VersusTowerData)]),
          postfix: new HarmonyMethod(TreasureSpawner_ctor_Postfix)
      );
    }

    /// <summary>
    /// Le mode TEST, et LUI SEUL.
    ///
    /// <b>C'est ici que le taux d'apparition se faisait ecraser.</b> Ce postfix tourne
    /// sur le CONSTRUCTEUR du TreasureSpawner, donc APRES le crochet de tour de
    /// <see cref="TreasureRates"/>, qui s'execute dedans. Il ecrivait un taux de 1 en
    /// dur - la frequence des FLECHES, la plus haute du jeu - des qu'un tirage tombait
    /// juste. Le reglage de rarete etait donc calcule correctement, puis jete : on avait
    /// beau demander 0,001, l'objet tombait comme des fleches.
    ///
    /// Le crochet de tour est desormais seul a decider, sauf en mode TEST ou l'on veut
    /// justement forcer la main. Meme correction que dans les mods trou noir, gravite,
    /// rotation et fleche-bombe, qui l'avaient deja recue.
    /// </summary>
    public static void TreasureSpawner_ctor_Postfix(TreasureSpawner __instance)
    {
      try
      {
        if (TFModFortRiseGameModePlaytagModule.Settings.periodicity != "Test")
        {
          return;
        }

        Pickups pickup = PlayTagPickup.PlayTagMeta.Pickups;

        // Meme en mode TEST, l'activation decide : sans quoi on ne pourrait plus
        // essayer une partie SANS la bombe.
        bool on = TFModFortRiseGameModePlaytagModule.activated()
            && __instance.Session.MatchSettings.Mode != PlayTagGameMode.PlayTagMode.Modes;

        float rate = on ? TestRate : 0f;
        __instance.TreasureRates[(int)pickup] = rate;

        Logger.Info($"[Test] bombe forcee a {rate}");
      }
      catch (Exception e)
      {
        Logger.Error("MyTreasureSpawner.TreasureSpawner_ctor_Postfix: " + e);
      }
    }

    /// <summary>
    /// Le taux du mode TEST : tres haut, pour que l'objet tombe a tous les coups.
    ///
    /// C'est le but du mode - verifier l'objet, pas l'equilibrer - et il ne sert qu'a
    /// cela.
    /// </summary>
    private const float TestRate = 100f;

    //public static void ctor_patch(On.TowerFall.TreasureSpawner.orig_ctor_Session_Int32Array_float_bool orig, TowerFall.TreasureSpawner self, Session session, int[] mask, float arrowChance, bool arrowShuffle)
    //{
    //  orig(self, session,mask, arrowChance, arrowShuffle);
    //  listPickupArrow.Add(Pickups.Arrows);
    //  listPickupArrow.Add(Pickups.BombArrows);
    //  listPickupArrow.Add(Pickups.SuperBombArrows);
    //  listPickupArrow.Add(Pickups.LaserArrows);
    //  listPickupArrow.Add(Pickups.BrambleArrows);
    //  listPickupArrow.Add(Pickups.DrillArrows);
    //  listPickupArrow.Add(Pickups.BoltArrows);
    //  listPickupArrow.Add(Pickups.FeatherArrows);
    //  listPickupArrow.Add(Pickups.TriggerArrows);
    //  listPickupArrow.Add(Pickups.PrismArrows);

    //  listPickupReplacement.Add(Pickups.Shield);
    //  listPickupReplacement.Add(Pickups.Wings);
    //  listPickupReplacement.Add(Pickups.SpeedBoots);
    //  listPickupReplacement.Add(Pickups.Mirror);
    //  listPickupReplacement.Add(Pickups.TimeOrb);
    //  listPickupReplacement.Add(Pickups.DarkOrb);
    //  listPickupReplacement.Add(Pickups.LavaOrb);
    //  listPickupReplacement.Add(Pickups.SpaceOrb);
    //  listPickupReplacement.Add(Pickups.ChaosOrb);
    //  listPickupReplacement.Add(Pickups.Bomb);
    //}

    //public static Pickups getPlayTagPickupFromRealPickup(Pickups pickup)
    //{
    //  switch (pickup)
    //  {
    //    case Pickups.Arrows: return ModRegisters.PickupType<PlayTagArrows>();
    //    case Pickups.BombArrows: return ModRegisters.PickupType<PlayTagBombArrows>();
    //    case Pickups.SuperBombArrows: return ModRegisters.PickupType<PlayTagSuperBombArrows>();
    //    case Pickups.LaserArrows: return ModRegisters.PickupType<PlayTagLaserArrows>();
    //    case Pickups.BrambleArrows: return ModRegisters.PickupType<PlayTagBrambleArrows>();
    //    case Pickups.DrillArrows: return ModRegisters.PickupType<PlayTagDrillArrows>();
    //    case Pickups.BoltArrows: return ModRegisters.PickupType<PlayTagBoltArrows>();
    //    case Pickups.FeatherArrows: return ModRegisters.PickupType<PlayTagFeatherArrows>();
    //    case Pickups.TriggerArrows: return ModRegisters.PickupType<PlayTagTriggerArrows>();
    //    case Pickups.PrismArrows: return ModRegisters.PickupType<PlayTagPrismArrows>();
    //    case Pickups.Shield: return ModRegisters.PickupType<PlayTagShield>();
    //    case Pickups.Wings: return ModRegisters.PickupType<PlayTagWings>();
    //    case Pickups.SpeedBoots: return ModRegisters.PickupType<PlayTagSpeedBoots>();
    //    case Pickups.Mirror: return ModRegisters.PickupType<PlayTagMirror>();
    //    case Pickups.TimeOrb: return ModRegisters.PickupType<PlayTagTimeOrb>();
    //    case Pickups.DarkOrb: return ModRegisters.PickupType<PlayTagDarkOrb>();
    //    case Pickups.LavaOrb: return ModRegisters.PickupType<PlayTagLavaOrb>();
    //    case Pickups.SpaceOrb: return ModRegisters.PickupType<PlayTagSpaceOrb>();
    //    default: throw new Exception("Pickup type not authorized!");
    //  }
    //}

    //public static List<TreasureChest> GetChestSpawnsForLevel_patch(
    //  On.TowerFall.TreasureSpawner.orig_GetChestSpawnsForLevel orig, 
    //  TowerFall.TreasureSpawner self,
    //  List<Vector2> chestPositions,
    //  List<Vector2> bigChestPositions)
    //{
    //  List <TreasureChest> chestSpawnsForLevel = orig(self,chestPositions, bigChestPositions);

    //  if (chestSpawnsForLevel.Count == 0)
    //  {
    //    return chestSpawnsForLevel;
    //  }

    //  if (TFModFortRiseGameModePlaytagModule.activated()
    //      && MySession.NbPlayTagPickupActivated == 0
    //      && self.Session.MatchSettings.Mode != ModRegisters.GameModeType<PlayTag>())
    //  {
    //    Random rnd = new Random();
    //    int draw;
    //    if (TFModFortRiseGameModePlaytagModule.Settings.periodicity == "Test")
    //    {
    //      draw = 1;
    //    }
    //    else
    //    {
    //      draw = rnd.Next(0, TFModFortRiseGameModePlaytagModule.Settings.treasureRate); 
    //    }
    //    for (var i = 0; draw == 1 && i < chestSpawnsForLevel.Count; i++)
    //    {
    //      var dynData = DynamicData.For(chestSpawnsForLevel[i]);
    //      List<Pickups> pickups = (List<Pickups>)dynData.Get("pickups");
    //      if (!PlayTagPickup.realPickupPossibleList.Contains(pickups[0]))
    //      {
    //        continue;
    //      }

    //      pickups[0] = getPlayTagPickupFromRealPickup(pickups[0]);
    //      MySession.NbPlayTagPickupActivated++;
    //      break;
    //    }
    //  }
    //  return chestSpawnsForLevel;
    //}
  }
}
