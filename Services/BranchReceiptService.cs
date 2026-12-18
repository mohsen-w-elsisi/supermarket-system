using SupermarketSystem.Auth;
using SupermarketSystem.Data;
using SupermarketSystem.Entities;

namespace SupermarketSystem.Services;

public class BranchReceiptService(
    IDataGateway dataGateway,
    LocationAuthorisationHandler authorisationHandler
    ) : BaseLocationService(authorisationHandler)
{
    private readonly IDataGateway DataGateway = dataGateway;

    public async Task<IReadOnlyList<Receipt>> GetReceipts()
    {
        Logger.LogEvent("Fetching branch receipts");
        await AuthorisationHandler.AssertAuthorised();
        return await FetchBranchReceipts();
    }

    public async Task<IReadOnlyList<QuantisedItem>> GetReceiptContents(int receiptId)
    {
        Logger.LogEvent($"Fetching contents for receipt #{receiptId}");
        await AuthorisationHandler.AssertAuthorised();

        IReadOnlyList<Receipt> receipts = await FetchBranchReceipts();
        if (!receipts.Any(receipt => receipt.Id == receiptId))
        {
            throw new KeyNotFoundException($"Receipt #{receiptId} was not found for branch #{LocationId.Id}.");
        }

        return await DataGateway.GetItemsInReceipt(receiptId);
    }

    private async Task<IReadOnlyList<Receipt>> FetchBranchReceipts()
    {
        IReadOnlyList<Receipt> onlineReceipts = await DataGateway.GetOnlinePurchasesBranch(LocationId.Id);
        IReadOnlyList<Receipt> onSiteReceipts = await DataGateway.GetOnSitePurchasesBranch(LocationId.Id);

        return onlineReceipts
            .Concat(onSiteReceipts)
            .OrderByDescending(receipt => receipt.Date)
            .ToArray();
    }
}
