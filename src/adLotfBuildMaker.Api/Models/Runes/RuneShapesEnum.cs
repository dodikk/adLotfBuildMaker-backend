namespace adLotfBuildMaker.Api.Models.Runes;

public enum RuneShapesEnum
{
      StrengthRune = 0
    , DexterityRune
    , RadianceRune
    , InfernoRune
}

public static class RuneShapesEnumCasting
{
  public static RuneSlotsEnum AsRuneSlot(this RuneShapesEnum self)
  {
      // ok to throw a built-in exception when not found
      return _runeToSlotMapping[self];
  }

  public static readonly string[] StringNamesCS = 
    RuneShapesEnum
        .GetValues<RuneShapesEnum>()
        .Select(e => e.ToString().ToLowerInvariant())
        .ToArray();

  public static readonly string[] StringNames =
  {
      // not RuneShapesEnum.GetValues().ToString() for better readability in ToLowerInvariant()
      "strength_rune"
    , "dexterity_rune"
    , "radiance_rune"
    , "inferno_rune"
  };

  public static string[] GetStringNames(this RuneShapesEnum self)
  {
      return StringNames;
  }

  public static string ToApiString(this RuneShapesEnum self)
  {
    return _runeToApiStringMapping[self];
  }

  public static RuneShapesEnum ParseFromApiString(string txtEnumValue)
  {
      return _apiStringToRuneShapeMapping[txtEnumValue.ToLowerInvariant()];
  }

  public static RuneShapesEnum ParseFromCsString(string txtEnumValue)
  {
      return _csStringToRuneShapeMapping[txtEnumValue.ToLowerInvariant()];
  }

  private static readonly Dictionary<string, RuneShapesEnum> _apiStringToRuneShapeMapping = new ()
  {
      { "strength_rune" , RuneShapesEnum.StrengthRune  }
    , { "dexterity_rune", RuneShapesEnum.DexterityRune }
    , { "radiance_rune" , RuneShapesEnum.RadianceRune  }
    , { "inferno_rune"  , RuneShapesEnum.InfernoRune   }
  };

  private static readonly Dictionary<RuneShapesEnum, string> _runeToApiStringMapping = new ()
  {
      {  RuneShapesEnum.StrengthRune , "strength_rune"  }
    , {  RuneShapesEnum.DexterityRune, "dexterity_rune" }
    , {  RuneShapesEnum.RadianceRune , "radiance_rune"  }
    , {  RuneShapesEnum.InfernoRune  , "inferno_rune"   }
  };

  private static readonly Dictionary<string, RuneShapesEnum> _csStringToRuneShapeMapping = new ()
  {
      { RuneShapesEnum.StrengthRune .ToString().ToLowerInvariant(), RuneShapesEnum.StrengthRune  }
    , { RuneShapesEnum.DexterityRune.ToString().ToLowerInvariant(), RuneShapesEnum.DexterityRune }
    , { RuneShapesEnum.RadianceRune .ToString().ToLowerInvariant(), RuneShapesEnum.RadianceRune  }
    , { RuneShapesEnum.InfernoRune  .ToString().ToLowerInvariant(), RuneShapesEnum.InfernoRune   }
  };

  private static readonly Dictionary<RuneShapesEnum, RuneSlotsEnum> _runeToSlotMapping = new()
  {
      { RuneShapesEnum.StrengthRune , RuneSlotsEnum.StrengthRuneSlot  }
    , { RuneShapesEnum.DexterityRune, RuneSlotsEnum.DexterityRuneSlot }
    , { RuneShapesEnum.RadianceRune , RuneSlotsEnum.RadianceRuneSlot  }
    , { RuneShapesEnum.InfernoRune  , RuneSlotsEnum.InfernoRuneSlot   }
  };
}
