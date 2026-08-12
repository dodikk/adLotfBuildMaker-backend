// using adLotfBuildMaker.Api.Data;
// using adLotfBuildMaker.Api.Features.Items.CreateItem;
// using adLotfBuildMaker.Api.Features.Items.DeleteItem;
// using adLotfBuildMaker.Api.Features.Items.GetItem;
// using adLotfBuildMaker.Api.Features.Items.GetItems;
// using adLotfBuildMaker.Api.Features.Items.UpdateItem;
// using adLotfBuildMaker.Api.Models;
//
// namespace adLotfBuildMaker.Api.Features.Items;
//
// public static class ItemsEndpoints
// {
//     public static void MapItems(this IEndpointRouteBuilder app)
//     {
//         var group = app.MapGroup("/items");
//
//         group.MapGetItems();
//         group.MapGetItem();
//         group.MapCreateItem();
//         group.MapUpdateItem();
//         group.MapDeleteItem();
//     }
// }
