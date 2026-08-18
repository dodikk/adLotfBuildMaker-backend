using adLotfBuildMaker.Api.Models.Runes;
using adLotfBuildMaker.Api.Features.Runes.Constants;
using Microsoft.Extensions.Caching.Hybrid;

namespace adLotfBuildMaker.Api.Features.Runes;

public static class  RunesApiCacheHelper
{
    public static async Task RefreshCachesOnRuneUpdatedAsync(
          Rune updatedRune
        , HybridCache cache
    )
    {
        ArgumentNullException.ThrowIfNull(updatedRune);
        ArgumentNullException.ThrowIfNull(cache);

        var updatedRuneDetails = new adLotfBuildMaker.Api.Features.Runes.GetRune.RuneDetailsDto(
              Id              : updatedRune.Id
            , Name            : updatedRune.Name
            , WeaponEffectText: updatedRune.WeaponEffectText
            , ShieldEffectText: updatedRune.ShieldEffectText
            , RuneShape       : updatedRune.RuneShape.ToApiString()
        );
        await cache.SetAsync(
              key  : string.Format(RuneEndpointNames.CacheKeyFormatSingleRune, updatedRune.Id)
            , value: updatedRuneDetails 
            , tags : [RuneEndpointNames.CacheTagRuneApi]
        );
        // await cache.RemoveAsync(RuneEndpointNames.CacheKeyAllRunes);
        await cache.RemoveByTagAsync(RuneEndpointNames.CacheTagRuneList);
    }
}