using SupermarketSystem.Auth;
using SupermarketSystem.Data;
using SupermarketSystem.DTOs;
using SupermarketSystem.Entities;

namespace SupermarketSystem.Services;

public class BranchDiscountService(
    IDataGateway dataGateway,
    LocationAuthorisationHandler authorisationHandler
    ) : BaseLocationService(authorisationHandler)
{
    private readonly IDataGateway DataGateway = dataGateway;

    public async Task<(
        IReadOnlyList<DiscountSummary> ActiveDiscounts,
        IReadOnlyList<DiscountedItem> DiscountedItems,
        IReadOnlyList<Item> AvailableItems)> GetBranchDiscountData()
    {
        Logger.LogEvent("Fetching branch discounts");
        await AuthorisationHandler.AssertAuthorised();
        AssertIsBranch();

        var summaries = await DataGateway.DiscountSummariesForBranch(LocationId.Id);
        var inventory = await DataGateway.GetInventoryOfBranch(LocationId.Id);
        var availableItems = await DataGateway.GetItemCatalog();
        var activeDiscounts = new List<DiscountSummary>();
        var discountedItems = new List<DiscountedItem>();
        var today = DateTime.Today;

        foreach (DiscountSummary summary in summaries)
        {
            if (!summary.Discount.IsActive)
                continue;

            activeDiscounts.Add(summary);
            discountedItems.AddRange(summary.Items.Select(item =>
                new DiscountedItem(
                    item,
                    summary.Discount.Amount,
                    inventory.FirstOrDefault(stock => stock.Item.Id == item.Id)?.Quantity ?? 0)));
        }

        return (activeDiscounts, discountedItems, availableItems);
    }

    public async Task CreateDiscount(DiscountCreationRequest request)
    {
        Logger.LogEvent("Creating discount");
        await AuthorisationHandler.AssertAuthorised();

        AssertIsBranch();
        await ValidateItems(request.Items);

        await DataGateway.CreateDiscount(request, out int discountId);
        await DataGateway.ApplyDiscountInBranch(LocationId.Id, discountId);
    }

    public async Task UpdateDiscount(int discountId, DiscountCreationRequest request)
    {
        Logger.LogEvent($"Updating discount #{discountId}");
        await AuthorisationHandler.AssertAuthorised();
        AssertIsBranch();
        await ValidateItems(request.Items);

        await DataGateway.UpdateDiscount(discountId, request, out int newDiscountId);
        await DataGateway.UnapplyDiscountInBranch(LocationId.Id, discountId);
        await DataGateway.ApplyDiscountInBranch(LocationId.Id, newDiscountId);
    }

    public async Task TerminateDiscount(int discountId)
    {
        Logger.LogEvent($"Terminating discount #{discountId} for this branch");
        await AuthorisationHandler.AssertAuthorised();
        AssertIsBranch();

        await DataGateway.UnapplyDiscountInBranch(LocationId.Id, discountId);
    }

    private async Task ValidateItems(IReadOnlyList<int> items)
    {
        // no duplicates
        int[] itemIds = items.Distinct().ToArray();
        if (itemIds.Length != items.Count)
            throw new ArgumentException("An item can only be selected once.");

        // all items exist
        IReadOnlyList<Item> catalog = await DataGateway.GetItemCatalog();
        if (itemIds.Any(id => !catalog.Any(item => item.Id == id)))
            throw new ArgumentException("The selection contains an item that is not in the catalog.", nameof(items));
    }

    private void AssertIsBranch()
    {
        if (LocationId.Type != EmploymentLocationType.Branch)
            throw new InvalidOperationException("Branch discounts require a branch location.");
    }
}
