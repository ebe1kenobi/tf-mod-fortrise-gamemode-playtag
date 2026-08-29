using System;
using FortRise;
using HarmonyLib;
using TowerFall;

namespace TFModFortRiseGameModePlaytag
{
  /// <summary>
  /// Cache le compteur de fleches quand le decompte de la bombe occupe sa place.
  ///
  /// Les deux se dessinent AU MEME ENDROIT, juste au-dessus de l'archer, et se
  /// chevauchaient : deux chiffres l'un sur l'autre ne se lisent ni l'un ni l'autre, et
  /// c'est le decompte qui compte - il dit combien de temps il reste a vivre.
  ///
  /// <b>La condition n'est plus le MODE, elle est l'ARCHER.</b> C'etait le defaut : le
  /// masquage ne s'appliquait qu'en mode PlayTag, alors que la bombe existe aussi comme
  /// objet a ramasser dans n'importe quelle partie - un match ordinaire, une partie avec
  /// le mod Power. Le decompte s'y affichait donc par-dessus le compteur de fleches, ce
  /// que ce fichier existe precisement pour eviter.
  ///
  /// Poser la question par archer est aussi plus juste que par mode : celui qui n'a pas
  /// la bombe garde son compteur, et il en a besoin puisqu'il peut encore tirer.
  ///
  /// C'est <c>ArrowHUD.Render</c> qui est saute, et non <c>Player.HUDRender</c> qui
  /// l'appelle. Cette derniere tient en trois lignes : elle est de celles que le JIT
  /// recopie dans son appelant, auquel cas le patch ne part jamais. C'est ce qui est
  /// arrive - le compteur revenait, mais surtout le decompte disparaissait et la manche
  /// ne finissait plus.
  ///
  /// Le mod Soccer fait la meme chose sur la meme methode. Les deux cohabitent : chacun
  /// ne rend faux que dans SON cas, donc celui qui passe en premier laisse toujours
  /// l'autre s'exprimer.
  /// </summary>
  public class MyArrowHUD : IHookable
  {
    public static void Load(IHarmony harmony)
    {
      // Prefix, pour POUVOIR sauter le rendu vanilla - un postfix ne le permet pas.
      harmony.Patch(
          AccessTools.DeclaredMethod(typeof(ArrowHUD), nameof(ArrowHUD.Render)),
          prefix: new HarmonyMethod(Render_patch)
      );
    }

    public static bool Render_patch(ArrowHUD __instance)
    {
      try
      {
        var level = Monocle.Engine.Instance?.Scene as Level;

        if (level?.Session?.MatchSettings == null)
        {
          return true;
        }

        // En mode PlayTag, personne ne garde son compteur : les fleches n'y sont pas le
        // sujet, et l'ecran doit rester lisible pour tout le monde.
        if (PlayTagGameMode.PlayTagMode != null
            && level.Session.MatchSettings.Mode == PlayTagGameMode.PlayTagMode.Modes)
        {
          return false;
        }

        // Ailleurs, seulement pour l'archer qui porte la bombe. Le composant appartient
        // a son archer : on le lit sur lui plutot que de deviner de qui il s'agit.
        return !MyPlayer.ShowsCountdown(__instance.Entity as Player);
      }
      catch (Exception)
      {
        // Un doute pendant le rendu ne doit jamais couter l'image : on laisse le jeu
        // dessiner ce qu'il allait dessiner.
        return true;
      }
    }
  }
}
