namespace adLotfBuildMaker.Api.Features.Runes.Constants;


public static class RuneEndpointNames
{
    public const string GetSingleRune = nameof(GetSingleRune);

    public const string RuneShapeEnumDescription = 
        @"RuneShape allowed values: strength_rune | dexterity_rune | radiance_rune | inferno_rune";

    public const string CacheKeyAllRunes = "all_runes";

    // TODO: [infosec] how to avoid "sql injection" into cache?
    public const string CacheKeyFormatRuneListSearch = @"runes?RuneShape={0}&WeaponId={1}";

    public const string CacheKeyFormatSingleRune = @"single_rune?id={0}";

    public const string CacheTagRuneList = "all_runes_tag";
    public const string CacheTagRuneApi = "runes_tag";
}  
