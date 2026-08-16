using System.Linq.Expressions;
using adLotfBuildMaker.Api.Data;
using adLotfBuildMaker.Api.Models.Runes;
using LinqKit;
using Microsoft.EntityFrameworkCore;


namespace adLotfBuildMaker.Api.Features.Runes.GetRunes;


public class GetMultipleRunesPredicateBuilder
{
    public GetMultipleRunesPredicateBuilder(
          adLotfBuildMakerContext dbContext
        , GetRunesListRequestDto apiRequest
    )
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(apiRequest);

        _dbContext = dbContext;
        _apiRequest = apiRequest;
    }

    public  async Task<
        Expression<Func<Rune, bool>>
    > BuildFilterPredicateAsync()
    {
        var shapePredicae = BuildShapeFilterPredicate();
        var weaponPredicate = await BuildWeaponFilterPredicateAsync();

        var predicate = PredicateBuilder.New<Rune>();
        predicate = predicate
            .Or(shapePredicae)
            .Or(weaponPredicate.And(shapePredicae));

        return predicate;
    }

    private async Task<
        Expression<Func<Rune, bool>>
    > BuildWeaponFilterPredicateAsync()
    {
        var matchingWeapons = await
        _dbContext.SocketSlotsOfWeapon.Where(dbSocketable => 
            dbSocketable.WeaponId == _apiRequest.WeaponId
        )
        .ToArrayAsync(
            // TODO: do we need this statement?
        );
        var weaponRunes = matchingWeapons.Select(dbSocketable => dbSocketable.RuneSlot);

        var predicate = PredicateBuilder.New<Rune>();
        predicate = predicate.Or(dbRune => 
               _apiRequest.WeaponId == null
            || weaponRunes.Contains(RuneSlotsEnum.UniversalRuneSlot)
            || weaponRunes.Contains(dbRune.RuneShape.AsRuneSlot())
        );

        return predicate;
    }

    private Expression<Func<Rune, bool>> BuildShapeFilterPredicate()
    {
        var predicate = PredicateBuilder.New<Rune>();
        predicate = predicate.Or(dbRune => 
               string.IsNullOrWhiteSpace(_apiRequest.RuneShape)
            || (
                
                RuneShapesEnumCasting.StringNames.Contains(_apiRequest.RuneShape)
                && dbRune.RuneShape == RuneShapesEnumCasting.ParseFromApiString(_apiRequest.RuneShape)
            )
        );

        return predicate;
    }


    private adLotfBuildMakerContext _dbContext;
    private GetRunesListRequestDto _apiRequest;
}