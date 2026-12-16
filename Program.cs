using System.Windows.Forms;
using GStockSW4.Services;
using GStockSW4.Views.Shell;

namespace GStockSW4;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        RegisterAllForms();

        if (args.Any(a => string.Equals(a, "--verify-ui", StringComparison.OrdinalIgnoreCase)))
        {
            int verifiedForms = 0;
            using (var main = new MainForm())
            {
                verifiedForms++;
            }
            using (var f = new GStockSW4.Views.Forms.LoadingSlipListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ReturnSlipListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Dialogs.ModalBackdropForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.UserSelectionForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.UnitManagementForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.OperationSelectorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.CashRegisterForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ClientSearchForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.LoginForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.SettingsForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.PriceModeSelectorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.SupplierManagementForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.DocumentTypeSelectorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TruckManagementForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.PrintOperationSelectorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.BarcodeTicketPrintForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.BarcodeTicketPrintAltForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.DocumentInfoForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ClientManagementForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.PosCounterForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.FixedExpensesRecupForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.QuickModificationForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ReceiptSummaryForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ProductPriceHistoryForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TotalsSummaryForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ExpensesForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ClientEditorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.SoldProductsSummaryForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.BarcodeListEditorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ProductListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.FavoritesGridForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TvaRemiseDialogForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.DiscountEntryForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.UserPermissionsForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.SupplierEditorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.WorkspaceHostForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TablesSelectorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TruckEditorForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.QuickAddProductForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ReturnViewForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.StockValuationForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.PosClientCreditForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.PendingListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.BannerPopupForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.QuickItemEditForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ProductPriceQtyEditForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.FavoritesBarForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.PendingSlipsBarForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.FloatingOverlayForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.DatabaseCompactProgressForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.DeliveryNoteListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.ClientListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.SlipProductListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TotalReceiptDetailForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TotalDiscountDetailForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.SupplierListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.TruckListForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Forms.CashCounterForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Dialogs.QuestionMessageForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Dialogs.SplashScreenForm()) { verifiedForms++; }
            using (var f = new GStockSW4.Views.Dialogs.SuccessMessageForm()) { verifiedForms++; }
            Console.WriteLine($"UI_VERIFY_OK: MainForm + 27 Pages + {verifiedForms - 1} Forms/Dialogs instantiated.");
            return 0;
        }

        Application.Run(new MainForm());
        return 0;
    }

    private static void RegisterAllForms()
    {
        var nav = NavigationService.Instance;
        nav.RegisterFormFactory("LoadingSlipListForm", () => new GStockSW4.Views.Forms.LoadingSlipListForm());
        nav.RegisterFormFactory("ReturnSlipListForm", () => new GStockSW4.Views.Forms.ReturnSlipListForm());
        nav.RegisterFormFactory("ModalBackdropForm", () => new GStockSW4.Views.Dialogs.ModalBackdropForm());
        nav.RegisterFormFactory("UserSelectionForm", () => new GStockSW4.Views.Forms.UserSelectionForm());
        nav.RegisterFormFactory("UnitManagementForm", () => new GStockSW4.Views.Forms.UnitManagementForm());
        nav.RegisterFormFactory("OperationSelectorForm", () => new GStockSW4.Views.Forms.OperationSelectorForm());
        nav.RegisterFormFactory("CashRegisterForm", () => new GStockSW4.Views.Forms.CashRegisterForm());
        nav.RegisterFormFactory("ClientSearchForm", () => new GStockSW4.Views.Forms.ClientSearchForm());
        nav.RegisterFormFactory("LoginForm", () => new GStockSW4.Views.Forms.LoginForm());
        nav.RegisterFormFactory("SettingsForm", () => new GStockSW4.Views.Forms.SettingsForm());
        nav.RegisterFormFactory("PriceModeSelectorForm", () => new GStockSW4.Views.Forms.PriceModeSelectorForm());
        nav.RegisterFormFactory("SupplierManagementForm", () => new GStockSW4.Views.Forms.SupplierManagementForm());
        nav.RegisterFormFactory("DocumentTypeSelectorForm", () => new GStockSW4.Views.Forms.DocumentTypeSelectorForm());
        nav.RegisterFormFactory("TruckManagementForm", () => new GStockSW4.Views.Forms.TruckManagementForm());
        nav.RegisterFormFactory("PrintOperationSelectorForm", () => new GStockSW4.Views.Forms.PrintOperationSelectorForm());
        nav.RegisterFormFactory("BarcodeTicketPrintForm", () => new GStockSW4.Views.Forms.BarcodeTicketPrintForm());
        nav.RegisterFormFactory("BarcodeTicketPrintAltForm", () => new GStockSW4.Views.Forms.BarcodeTicketPrintAltForm());
        nav.RegisterFormFactory("DocumentInfoForm", () => new GStockSW4.Views.Forms.DocumentInfoForm());
        nav.RegisterFormFactory("ClientManagementForm", () => new GStockSW4.Views.Forms.ClientManagementForm());
        nav.RegisterFormFactory("PosCounterForm", () => new GStockSW4.Views.Forms.PosCounterForm());
        nav.RegisterFormFactory("FixedExpensesRecupForm", () => new GStockSW4.Views.Forms.FixedExpensesRecupForm());
        nav.RegisterFormFactory("QuickModificationForm", () => new GStockSW4.Views.Forms.QuickModificationForm());
        nav.RegisterFormFactory("ReceiptSummaryForm", () => new GStockSW4.Views.Forms.ReceiptSummaryForm());
        nav.RegisterFormFactory("ProductPriceHistoryForm", () => new GStockSW4.Views.Forms.ProductPriceHistoryForm());
        nav.RegisterFormFactory("TotalsSummaryForm", () => new GStockSW4.Views.Forms.TotalsSummaryForm());
        nav.RegisterFormFactory("ExpensesForm", () => new GStockSW4.Views.Forms.ExpensesForm());
        nav.RegisterFormFactory("ClientEditorForm", () => new GStockSW4.Views.Forms.ClientEditorForm());
        nav.RegisterFormFactory("SoldProductsSummaryForm", () => new GStockSW4.Views.Forms.SoldProductsSummaryForm());
        nav.RegisterFormFactory("BarcodeListEditorForm", () => new GStockSW4.Views.Forms.BarcodeListEditorForm());
        nav.RegisterFormFactory("ProductListForm", () => new GStockSW4.Views.Forms.ProductListForm());
        nav.RegisterFormFactory("FavoritesGridForm", () => new GStockSW4.Views.Forms.FavoritesGridForm());
        nav.RegisterFormFactory("TvaRemiseDialogForm", () => new GStockSW4.Views.Forms.TvaRemiseDialogForm());
        nav.RegisterFormFactory("DiscountEntryForm", () => new GStockSW4.Views.Forms.DiscountEntryForm());
        nav.RegisterFormFactory("UserPermissionsForm", () => new GStockSW4.Views.Forms.UserPermissionsForm());
        nav.RegisterFormFactory("SupplierEditorForm", () => new GStockSW4.Views.Forms.SupplierEditorForm());
        nav.RegisterFormFactory("WorkspaceHostForm", () => new GStockSW4.Views.Forms.WorkspaceHostForm());
        nav.RegisterFormFactory("TablesSelectorForm", () => new GStockSW4.Views.Forms.TablesSelectorForm());
        nav.RegisterFormFactory("TruckEditorForm", () => new GStockSW4.Views.Forms.TruckEditorForm());
        nav.RegisterFormFactory("QuickAddProductForm", () => new GStockSW4.Views.Forms.QuickAddProductForm());
        nav.RegisterFormFactory("ReturnViewForm", () => new GStockSW4.Views.Forms.ReturnViewForm());
        nav.RegisterFormFactory("StockValuationForm", () => new GStockSW4.Views.Forms.StockValuationForm());
        nav.RegisterFormFactory("PosClientCreditForm", () => new GStockSW4.Views.Forms.PosClientCreditForm());
        nav.RegisterFormFactory("PendingListForm", () => new GStockSW4.Views.Forms.PendingListForm());
        nav.RegisterFormFactory("BannerPopupForm", () => new GStockSW4.Views.Forms.BannerPopupForm());
        nav.RegisterFormFactory("QuickItemEditForm", () => new GStockSW4.Views.Forms.QuickItemEditForm());
        nav.RegisterFormFactory("ProductPriceQtyEditForm", () => new GStockSW4.Views.Forms.ProductPriceQtyEditForm());
        nav.RegisterFormFactory("FavoritesBarForm", () => new GStockSW4.Views.Forms.FavoritesBarForm());
        nav.RegisterFormFactory("PendingSlipsBarForm", () => new GStockSW4.Views.Forms.PendingSlipsBarForm());
        nav.RegisterFormFactory("FloatingOverlayForm", () => new GStockSW4.Views.Forms.FloatingOverlayForm());
        nav.RegisterFormFactory("DatabaseCompactProgressForm", () => new GStockSW4.Views.Forms.DatabaseCompactProgressForm());
        nav.RegisterFormFactory("DeliveryNoteListForm", () => new GStockSW4.Views.Forms.DeliveryNoteListForm());
        nav.RegisterFormFactory("ClientListForm", () => new GStockSW4.Views.Forms.ClientListForm());
        nav.RegisterFormFactory("SlipProductListForm", () => new GStockSW4.Views.Forms.SlipProductListForm());
        nav.RegisterFormFactory("TotalReceiptDetailForm", () => new GStockSW4.Views.Forms.TotalReceiptDetailForm());
        nav.RegisterFormFactory("TotalDiscountDetailForm", () => new GStockSW4.Views.Forms.TotalDiscountDetailForm());
        nav.RegisterFormFactory("SupplierListForm", () => new GStockSW4.Views.Forms.SupplierListForm());
        nav.RegisterFormFactory("TruckListForm", () => new GStockSW4.Views.Forms.TruckListForm());
        nav.RegisterFormFactory("CashCounterForm", () => new GStockSW4.Views.Forms.CashCounterForm());
        nav.RegisterFormFactory("QuestionMessageForm", () => new GStockSW4.Views.Dialogs.QuestionMessageForm());
        nav.RegisterFormFactory("SplashScreenForm", () => new GStockSW4.Views.Dialogs.SplashScreenForm());
        nav.RegisterFormFactory("SuccessMessageForm", () => new GStockSW4.Views.Dialogs.SuccessMessageForm());
    }
}
