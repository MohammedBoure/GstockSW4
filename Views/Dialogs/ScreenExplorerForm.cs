using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Dialogs;

/// <summary>
/// Interactive screen launcher (press F12 in MainForm) to preview all 27 pages and 61 forms/dialogs.
/// </summary>
public sealed class ScreenExplorerForm : Form
{
    private static readonly (string Key, string ClassName, string Title)[] PagesList =
    {
        ("Accueil", "PageAccueil", "Accueil"),
        ("AjouteruneCommande", "PageAjouterCommande", "AF"),
        ("Ajouterunproduit", "PageAjouterProduit", "AP"),
        ("ModifieruneCommande", "PageModifierCommande", "MF"),
        ("ModifierunProduit", "PageModifierProduit", "MP"),
        ("inventaire", "PageInventaire", "Inv"),
        ("AdvOfficePage4", "PagePrixCasse", "PC"),
        ("Achat", "PageAchat", "AA"),
        ("Modifierachat", "PageModifierAchat", "MA"),
        ("camionges", "PageCamionChargement", "Cha"),
        ("AdvOfficePage5", "PageCamionRetour", "Ret"),
        ("AdvOfficePage9", "PageAdministration", "AD"),
        ("AdvOfficePage11", "PageVenteAccueil", "V"),
        ("AdvOfficePage12", "PageProduitAccueil", "P"),
        ("AdvOfficePage13", "PageAchatAccueil", "A"),
        ("AdvOfficePage14", "PageCamionAccueil", "GC"),
        ("AdvOfficePage15", "PageModifierChargement", "MChar"),
        ("AdvOfficePage16", "PageStatistiquesAccueil", "S"),
        ("AdvOfficePage17", "PageRecup", "RP"),
        ("AdvOfficePage18", "PageStatsProduits", "SP"),
        ("AdvOfficePage19", "PageStatsClients", "CS"),
        ("AdvOfficePage20", "PageStockDetails", "ST"),
        ("AdvOfficePage21", "PageMagasin", "MG"),
        ("AdvOfficePage22", "PageDepenses", "DP"),
        ("AdvOfficePage23", "PageFournisseurs", "PR"),
        ("Home", "PageHome", "Home"),
        ("AdvOfficePage24", "PageLogs", "LOG")
    };

    private static readonly (string DelphiName, string ClassName, string Subfolder, string Caption)[] FormsList =
    {
        ("TFORM10", "LoadingSlipListForm", "Forms", "Liste des Bons de Chargement"),
        ("TFORM11", "ReturnSlipListForm", "Forms", "Liste des Bons de Retour"),
        ("TFORM13", "ModalBackdropForm", "Dialogs", "Form13"),
        ("TFORM14", "UserSelectionForm", "Forms", "Form14"),
        ("TFORM15", "UnitManagementForm", "Forms", "UnitManagementForm"),
        ("TFORM16", "OperationSelectorForm", "Forms", "Form16"),
        ("TFORM18", "CashRegisterForm", "Forms", "Caisse"),
        ("TFORM19", "ClientSearchForm", "Forms", "Form19"),
        ("TFORM2", "LoginForm", "Forms", "Identification"),
        ("TFORM20", "SettingsForm", "Forms", "Form20"),
        ("TFORM21", "PriceModeSelectorForm", "Forms", "Form21"),
        ("TFORM23", "SupplierManagementForm", "Forms", "SupplierManagementForm"),
        ("TFORM24", "DocumentTypeSelectorForm", "Forms", "DocumentTypeSelectorForm"),
        ("TFORM25", "TruckManagementForm", "Forms", "S"),
        ("TFORM26", "PrintOperationSelectorForm", "Forms", "Form26"),
        ("TFORM27", "BarcodeTicketPrintForm", "Forms", "Form27"),
        ("TFORM28", "BarcodeTicketPrintAltForm", "Forms", "Impression de tickets codes à barres "),
        ("TFORM29", "DocumentInfoForm", "Forms", "Form29"),
        ("TFORM3", "ClientManagementForm", "Forms", "Gestion de Client"),
        ("TFORM30", "PosCounterForm", "Forms", "Form30"),
        ("TFORM31", "FixedExpensesRecupForm", "Forms", "Recup"),
        ("TFORM32", "QuickModificationForm", "Forms", "QuickModificationForm"),
        ("TFORM33", "ReceiptSummaryForm", "Forms", "Form33"),
        ("TFORM34", "ProductPriceHistoryForm", "Forms", "Form34"),
        ("TFORM35", "TotalsSummaryForm", "Forms", "TotalsSummaryForm"),
        ("TFORM36", "ExpensesForm", "Forms", "Dépenses"),
        ("TFORM37", "ClientEditorForm", "Forms", "Form37"),
        ("TFORM38", "SoldProductsSummaryForm", "Forms", "SoldProductsSummaryForm"),
        ("TFORM39", "BarcodeListEditorForm", "Forms", "BarcodeListEditorForm"),
        ("TFORM4", "ProductListForm", "Forms", "Liste des produits"),
        ("TFORM40", "FavoritesGridForm", "Forms", "Form40"),
        ("TFORM41", "TvaRemiseDialogForm", "Forms", "TvaRemiseDialogForm"),
        ("TFORM42", "DiscountEntryForm", "Forms", "Form42"),
        ("TFORM43", "UserPermissionsForm", "Forms", "Form43"),
        ("TFORM44", "SupplierEditorForm", "Forms", "SupplierEditorForm"),
        ("TFORM45", "WorkspaceHostForm", "Forms", "Form45"),
        ("TFORM46", "TablesSelectorForm", "Forms", "Form46"),
        ("TFORM47", "TruckEditorForm", "Forms", "Form47"),
        ("TFORM48", "QuickAddProductForm", "Forms", "x"),
        ("TFORM49", "ReturnViewForm", "Forms", "Form49"),
        ("TFORM5", "StockValuationForm", "Forms", "Stock"),
        ("TFORM50", "PosClientCreditForm", "Forms", "Form50"),
        ("TFORM51", "PendingListForm", "Forms", "Form51"),
        ("TFORM52", "BannerPopupForm", "Forms", "Form52"),
        ("TFORM53", "QuickItemEditForm", "Forms", "QuickItemEditForm"),
        ("TFORM54", "ProductPriceQtyEditForm", "Forms", "ProductPriceQtyEditForm"),
        ("TFORM55", "FavoritesBarForm", "Forms", "Form55"),
        ("TFORM56", "PendingSlipsBarForm", "Forms", "Form56"),
        ("TFORM57", "FloatingOverlayForm", "Forms", "Form57"),
        ("TFORM58", "DatabaseCompactProgressForm", "Forms", "Form58"),
        ("TFORM59", "DeliveryNoteListForm", "Forms", "Form59"),
        ("TFORM6", "ClientListForm", "Forms", "Liste des clients"),
        ("TFORM60", "SlipProductListForm", "Forms", "Form60"),
        ("TFORM61", "TotalReceiptDetailForm", "Forms", "Détail du recette Total    "),
        ("TFORM62", "TotalDiscountDetailForm", "Forms", "Détail du Remise Total"),
        ("TFORM7", "SupplierListForm", "Forms", "Liste des Fournisseurs"),
        ("TFORM8", "TruckListForm", "Forms", "Liste des camion"),
        ("TFORM9", "CashCounterForm", "Forms", "Form9"),
        ("TQUESMS", "QuestionMessageForm", "Dialogs", "QUESMS"),
        ("TSPLASHSCREEN", "SplashScreenForm", "Dialogs", "splashscreen"),
        ("TSUCCESMS", "SuccessMessageForm", "Dialogs", "Infos - GStock")
    };

    public ScreenExplorerForm()
    {
        GStockDialogTheme.ApplyDialogChrome(this, "Explorateur d'écrans GStockSW4 (F12)", 880, 580);

        var secPages = GStockDialogTheme.CreateSectionHeader("Pages (27)", 16, 46, 405);
        var secForms = GStockDialogTheme.CreateSectionHeader("Formulaires & Dialogues (61)", 435, 46, 429);

        var pagesBorder = new Panel
        {
            Location = new Point(16, 76),
            Size = new Size(405, 434),
            BackColor = Color.FromArgb(69, 170, 242),
            Padding = new Padding(1)
        };
        var lbPages = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            Font = UiFontStore.GetFont("Arial", 9.0f)
        };
        foreach (var p in PagesList)
            lbPages.Items.Add($"[Page] {p.ClassName} ({p.Key}) - {p.Title}");
        pagesBorder.Controls.Add(lbPages);

        var btnGoPage = GStockDialogTheme.CreateButton("Afficher la Page dans MainForm", 16, 518, 405, 46, GStockButtonTone.Sky, "img_1c8b53c1811c.png");
        void OpenSelectedPage()
        {
            if (lbPages.SelectedIndex >= 0)
            {
                NavigationService.Instance.NavigateToPage(PagesList[lbPages.SelectedIndex].Key);
                Close();
            }
        }
        btnGoPage.Click += (_, _) => OpenSelectedPage();
        lbPages.DoubleClick += (_, _) => OpenSelectedPage();

        var formsBorder = new Panel
        {
            Location = new Point(435, 76),
            Size = new Size(429, 434),
            BackColor = Color.FromArgb(69, 170, 242),
            Padding = new Padding(1)
        };
        var lbForms = new ListBox
        {
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = Color.White,
            Font = UiFontStore.GetFont("Arial", 9.0f)
        };
        foreach (var f in FormsList)
            lbForms.Items.Add($"[{f.Subfolder}] {f.ClassName} ({f.DelphiName}) - {f.Caption}");
        formsBorder.Controls.Add(lbForms);

        var btnOpenForm = GStockDialogTheme.CreateButton("Ouvrir le Formulaire", 435, 518, 429, 46, GStockButtonTone.Sky, "img_70bf7b1d7224.png");
        btnOpenForm.Click += (_, _) =>
        {
            if (lbForms.SelectedIndex >= 0)
                NavigationService.Instance.ShowModalForm(FormsList[lbForms.SelectedIndex].ClassName, this, false);
        };
        lbForms.DoubleClick += (_, _) =>
        {
            if (lbForms.SelectedIndex >= 0)
                NavigationService.Instance.ShowModalForm(FormsList[lbForms.SelectedIndex].ClassName, this, false);
        };

        Controls.AddRange([secPages, secForms, pagesBorder, btnGoPage, formsBorder, btnOpenForm]);
    }
}
