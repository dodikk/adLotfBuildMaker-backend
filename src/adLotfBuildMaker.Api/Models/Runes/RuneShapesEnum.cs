namespace adLotfBuildMaker.Api.Models.Runes;

public enum RuneShapesEnum
{
      StrengthRune
    , DexterityRune
    , RadianceRune
    , InfernoRune
}

public static class RuneShapesEnumCasting
{
  private static readonly Dictionary<RuneShapesEnum, RuneSlotsEnum> _runeToSlotMapping = new()
  {
      { RuneShapesEnum.StrengthRune , RuneSlotsEnum.StrengthRuneSlot  }
    , { RuneShapesEnum.DexterityRune, RuneSlotsEnum.DexterityRuneSlot }
    , { RuneShapesEnum.RadianceRune , RuneSlotsEnum.RadianceRuneSlot  }
    , { RuneShapesEnum.InfernoRune  , RuneSlotsEnum.InfernoRuneSlot   }
  };

  public static RuneSlotsEnum AsRuneSlot(this RuneShapesEnum self)
  {
      // ok to throw a built-in exception when not found
      return _runeToSlotMapping[self];
  }
}
