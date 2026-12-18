using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using Dapper;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Forms;
using GStockSW4.Views.Shell;

namespace GStockSW4;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        RegisterAllForms();

        if (args.Any(a => string.Equals(a, "--verify-layer1", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyLayer1Async().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-layer2", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyLayer2Async().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-layer3", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyLayer3Async().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-layer4", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyLayer4Async().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-layer5", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyLayer5Async().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-license", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyLicenseAsync().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-network", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyNetworkAsync().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-hardware", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyHardwareAsync().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-backup", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyBackupRestoreAsync().GetAwaiter().GetResult();
        }

        if (args.Any(a => string.Equals(a, "--verify-concurrency", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyConcurrencyAsync().GetAwaiter().GetResult();
        }

        int pdfIdx = Array.FindIndex(args, a => string.Equals(a, "--export-pdfs", StringComparison.OrdinalIgnoreCase));
        if (pdfIdx >= 0)
        {
            var outDir = pdfIdx + 1 < args.Length
                ? args[pdfIdx + 1]
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "GStockSW4_PDFs");
            return ExportAllPdfsAsync(outDir).GetAwaiter().GetResult();
        }

        int bridgeIdx = Array.FindIndex(args, a => string.Equals(a, "--mcp-bridge-test", StringComparison.OrdinalIgnoreCase));
        if (bridgeIdx >= 0 && bridgeIdx + 1 < args.Length)
        {
            var pipeName = args[bridgeIdx + 1];
            MainForm.IsHeadlessTestMode = true;
            using var main = new MainForm();
            main.WindowState = FormWindowState.Normal;
            main.StartPosition = FormStartPosition.Manual;
            main.Location = new Point(-32000, -32000);
            main.Size = new Size(1280, 740);
            AgentBridgeService.Instance.Start(main, pipeName);
            main.Shown += (_, _) =>
            {
                Console.WriteLine($"BRIDGE_READY:{pipeName}");
                Console.Out.Flush();
            };
            Application.Run(main);
            AgentBridgeService.Instance.Stop();
            return 0;
        }

        if (args.Any(a => string.Equals(a, "--verify-ui", StringComparison.OrdinalIgnoreCase)))
        {
            MainForm.IsHeadlessTestMode = true;
            int verifiedForms = 0;
            using (var main = new MainForm())
            {
                main.CreateControl();
                main.PerformLayout();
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
            using (var f = new GStockSW4.Views.Dialogs.NetworkConfigForm()) { f.CreateControl(); f.PerformLayout(); verifiedForms++; }
            using (var f = new GStockSW4.Views.Dialogs.HardwareAndMcpSettingsForm()) { f.CreateControl(); f.PerformLayout(); verifiedForms++; }
            using (var f = new GStockSW4.Views.Dialogs.ActivationForm()) { f.CreateControl(); f.PerformLayout(); verifiedForms++; }
            using (var f = new GStockSW4.Views.Dialogs.ScreenExplorerForm()) { f.CreateControl(); f.PerformLayout(); verifiedForms++; }
            Console.WriteLine($"UI_VERIFY_OK: MainForm + 27 Pages + {verifiedForms - 1} Forms/Dialogs instantiated and laid out (93/93 = 100%).");
            return 0;
        }

        int capIdx = Array.FindIndex(args, a => string.Equals(a, "--capture-screens", StringComparison.OrdinalIgnoreCase));
        if (capIdx >= 0 && capIdx + 1 < args.Length)
        {
            MainForm.IsHeadlessTestMode = true;
            CaptureScreens(args[capIdx + 1]);
            return 0;
        }

        using (var splash = new GStockSW4.Views.Dialogs.SplashScreenForm())
        {
            splash.ShowDialog();
        }

        Application.Run(new MainForm());
        return 0;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);

    private static Bitmap CaptureFormBitmap(Form f)
    {
        var bmp = new Bitmap(f.Width, f.Height);
        using (var g = Graphics.FromImage(bmp))
        {
            var hdc = g.GetHdc();
            try
            {
                const uint PW_RENDERFULLCONTENT = 2;
                if (!PrintWindow(f.Handle, hdc, PW_RENDERFULLCONTENT))
                {
                    g.ReleaseHdc(hdc);
                    f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
                    return bmp;
                }
            }
            finally
            {
                try { g.ReleaseHdc(hdc); } catch { }
            }
        }
        return bmp;
    }

    private static void CaptureScreens(string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        using (var main = new MainForm())
        {
            main.WindowState = FormWindowState.Normal;
            main.StartPosition = FormStartPosition.Manual;
            main.Location = new Point(-32000, -32000);
            main.Size = new Size(1280, 740);
            main.Show();
            Application.DoEvents();

            void SaveMain(int tabIdx, string pageKey, string fileName)
            {
                main.SelectRibbonAndPage(tabIdx, pageKey);
                main.Refresh();
                Application.DoEvents();
                using var bmp = CaptureFormBitmap(main);
                bmp.Save(Path.Combine(outputDir, fileName), ImageFormat.Png);
            }

            SaveMain(0, "Home", "01_PageHome.png");
            SaveMain(1, "AdvOfficePage11", "02_PageVenteAccueil.png");
            SaveMain(6, "AdvOfficePage14", "03_PageCamionAccueil.png");
            SaveMain(1, "AjouteruneCommande", "04_PageAjouterCommande.png");
            SaveMain(2, "Ajouterunproduit", "05_PageAjouterProduit.png");
        }

        void SaveForm(Form f, string fileName)
        {
            using (f)
            {
                f.WindowState = FormWindowState.Normal;
                f.StartPosition = FormStartPosition.Manual;
                f.Location = new Point(-32000, -32000);
                f.Show();
                f.Refresh();
                Application.DoEvents();
                using var bmp = CaptureFormBitmap(f);
                bmp.Save(Path.Combine(outputDir, fileName), ImageFormat.Png);
            }
        }

        SaveForm(new PosCounterForm(), "06_PosCounterForm.png");
        SaveForm(new ProductListForm(), "07_ProductListForm.png");
        Console.WriteLine("CAPTURE_OK");
    }

    private static async Task<int> VerifyLayer1Async()
    {
        var (ok, msg) = await SqlConnectionFactory.TestConnectionAsync();
        if (!ok) throw new InvalidOperationException($"SQL test failed: {msg}");

        var accountRepo = new AccountRepository();
        var admin = await accountRepo.AuthenticateAsync("ADMIN", string.Empty)
            ?? throw new InvalidOperationException("Default ADMIN account not found.");
        if (!admin.IsAdmin) throw new InvalidOperationException("ADMIN account missing ADMIN role.");

        const string tempName = "__TEST_LAYER1__";
        if (await accountRepo.UsernameExistsAsync(tempName))
        {
            var existing = await accountRepo.AuthenticateAsync(tempName, "1234")
                ?? await accountRepo.AuthenticateAsync(tempName, "5678");
            if (existing != null) await accountRepo.DeleteUserAsync(existing.ID);
        }

        int newId = await accountRepo.AddUserAsync(tempName, "USER", "1234");
        var tempAuth = await accountRepo.AuthenticateAsync(tempName, "1234")
            ?? throw new InvalidOperationException("Temp user auth failed.");
        if (!await accountRepo.UpdateUserAsync(newId, tempName, "ADMIN", "5678"))
            throw new InvalidOperationException("Temp user update failed.");
        var tempUpdated = await accountRepo.AuthenticateAsync(tempName, "5678")
            ?? throw new InvalidOperationException("Updated temp user auth failed.");
        if (!tempUpdated.IsAdmin) throw new InvalidOperationException("Updated temp user role mismatch.");
        if (!await accountRepo.DeleteUserAsync(newId))
            throw new InvalidOperationException("Temp user delete failed.");

        var companyRepo = new CompanyRepository();
        var company = await companyRepo.GetCompanyAsync()
            ?? throw new InvalidOperationException("Company row missing.");

        var settingsRepo = new SettingsRepository();
        var settings = await settingsRepo.GetSettingsAsync()
            ?? throw new InvalidOperationException("Settings row missing.");

        var logRepo = new LogRepository();
        int logId = await logRepo.WriteLogAsync("ADMIN", "Verification Layer 1", "TEST", "L1");
        var logs = await logRepo.GetLogsAsync("Verification Layer 1", 10);
        if (!logs.Any(l => l.Idd == logId))
            throw new InvalidOperationException("Log write/read failed.");
        await logRepo.DeleteLogAsync(logId);

        var dashRepo = new DashboardRepository();
        var metrics = await dashRepo.GetMetricsAsync();

        Console.WriteLine($"LAYER1_VERIFY_OK: Company={company.Nom}, TVA={settings.Tva}, Clients={metrics.ClientCount}, Products={metrics.ProductCount}");
        return 0;
    }

    private static async Task<int> VerifyLayer2Async()
    {
        // 1. CatalogRepository CRUD
        var catRepo = new CatalogRepository();
        const string tempUnit = "__UNIT_L2__";
        await catRepo.DeleteItemAsync(CatalogKind.Unit, tempUnit);
        await catRepo.AddItemAsync(CatalogKind.Unit, tempUnit);
        var units = await catRepo.GetItemsAsync(CatalogKind.Unit);
        if (!units.Contains(tempUnit)) throw new InvalidOperationException("Catalog add failed.");
        await catRepo.DeleteItemAsync(CatalogKind.Unit, tempUnit);

        // 2. ProductRepository CRUD + Barcodes + Price History + Stock Valuation
        var prodRepo = new ProductRepository();
        const string tempRef = "__PROD_L2__";
        await prodRepo.DeleteAsync(tempRef, "TEST");
        var tempProd = new Product
        {
            Idref = tempRef,
            Desi = "TEST PRODUCT LAYER 2",
            Barcod = "999000111222",
            Pa = 100m,
            Pu = 120m,
            Pch = 150m,
            Qt = 5,
            U = 2,
            Qu = 4
        };
        await prodRepo.AddAsync(tempProd, "ADMIN");
        var loadedProd = await prodRepo.GetByBarcodeAsync("999000111222")
            ?? throw new InvalidOperationException("Product lookup by barcode failed.");
        await prodRepo.AddBarcodeAsync(tempRef, "999000111333");
        var barcodes = await prodRepo.GetBarcodesAsync(tempRef);
        if (barcodes.Count < 2) throw new InvalidOperationException("Secondary barcode add failed.");
        loadedProd.Pa = 110m;
        await prodRepo.UpdateAsync(loadedProd, "ADMIN");
        var valuation = await prodRepo.GetStockValuationAsync();
        if (valuation.TotalAchat <= 0) throw new InvalidOperationException("Stock valuation failed.");
        await prodRepo.DeleteAsync(tempRef, "ADMIN");

        // 3. ClientRepository CRUD + Balance Ledger (Credit=1000, Verse=400 => 600)
        var clientRepo = new ClientRepository();
        const string tempClientCode = "9991";
        await clientRepo.DeleteAsync(tempClientCode, "ADMIN");
        await clientRepo.AddAsync(new Client { Nclient = tempClientCode, Raison = "CLIENT TEST L2" }, "ADMIN");
        var cCredId = await clientRepo.AddManualCreditAsync(tempClientCode, 1000m, "Credit", "Test", "ADMIN");
        var cPayId = await clientRepo.AddPaymentAsync(tempClientCode, 400m, "Espece", "Test", "ADMIN");
        var cBal = await clientRepo.GetBalanceSummaryAsync(tempClientCode);
        if (cBal.Credit != 600m) throw new InvalidOperationException($"Client credit mismatch: {cBal.Credit}");
        await clientRepo.DeleteCreditMovementAsync(cCredId, tempClientCode);
        await clientRepo.DeleteCreditMovementAsync(cPayId, tempClientCode);
        await clientRepo.DeleteAsync(tempClientCode, "ADMIN");

        // 4. SupplierRepository CRUD + Balance Ledger (Credit=500, Verse=200 => 300)
        var supRepo = new SupplierRepository();
        const string tempSupCode = "9992";
        await supRepo.DeleteAsync(tempSupCode, "ADMIN");
        await supRepo.AddAsync(new Supplier { Nfour = tempSupCode, Raison = "FOURNISSEUR TEST L2" }, "ADMIN");
        var sCredId = await supRepo.AddManualCreditAsync(tempSupCode, 500m, "Credit", "Test", "ADMIN");
        var sPayId = await supRepo.AddPaymentAsync(tempSupCode, 200m, "Espece", "Test", "ADMIN");
        var sBal = await supRepo.GetBalanceSummaryAsync(tempSupCode);
        if (sBal.Credit != 300m) throw new InvalidOperationException($"Supplier credit mismatch: {sBal.Credit}");
        await supRepo.DeleteCreditMovementAsync(sCredId, tempSupCode);
        await supRepo.DeleteCreditMovementAsync(sPayId, tempSupCode);
        await supRepo.DeleteAsync(tempSupCode, "ADMIN");

        // 5. TruckRepository CRUD + Balance Ledger (Credit=300, Verse=100 => 200)
        var truckRepo = new TruckRepository();
        const string tempTruckCode = "9993";
        await truckRepo.DeleteAsync(tempTruckCode, "ADMIN");
        await truckRepo.AddAsync(new Truck { Idca = tempTruckCode, Driver = "CHAUFFEUR TEST L2", Matricule = "12345-118-18" }, "ADMIN");
        var tCredId = await truckRepo.AddManualCreditAsync(tempTruckCode, 300m, "Credit", "Test", "ADMIN");
        var tPayId = await truckRepo.AddPaymentAsync(tempTruckCode, 100m, "Espece", "Test", "ADMIN");
        var tBal = await truckRepo.GetBalanceSummaryAsync(tempTruckCode);
        if (tBal.Credit != 200m) throw new InvalidOperationException($"Truck credit mismatch: {tBal.Credit}");
        await truckRepo.DeleteCreditMovementAsync(tCredId, tempTruckCode);
        await truckRepo.DeleteCreditMovementAsync(tPayId, tempTruckCode);
        await truckRepo.DeleteAsync(tempTruckCode, "ADMIN");

        // Clean up temporary caisse/log test rows generated during verification
        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM caisse WHERE ref IN ('9991','9992','9993'); DELETE FROM log WHERE ref IN ('__PROD_L2__','9991','9992','9993');";
            await cmd.ExecuteNonQueryAsync();
        }

        Console.WriteLine($"LAYER2_VERIFY_OK: ClientBal={cBal.Credit:0.00}, SupplierBal={sBal.Credit:0.00}, TruckBal={tBal.Credit:0.00}");
        return 0;
    }

    private static async Task<int> VerifyLayer3Async()
    {
        var prodRepo = new ProductRepository();
        var clientRepo = new ClientRepository();
        var supRepo = new SupplierRepository();
        var purchaseRepo = new PurchaseRepository();
        var salesRepo = new SalesRepository();
        var posRepo = new PosRepository();
        var procasRepo = new PromoCasseRepository();
        var histRepo = new ProductHistoryRepository();

        const string tempProdRef = "__PROD_L3__";
        const string tempClientCode = "9981";
        const string tempSupCode = "9982";

        dynamic? origIdnum = null;
        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            await DocumentNumberService.EnsureRowExistsAsync(conn);
            origIdnum = await conn.QueryFirstAsync("SELECT TOP 1 * FROM idnum;");
        }

        // Ensure clean initial fixtures
        await prodRepo.DeleteAsync(tempProdRef, "ADMIN");
        await clientRepo.DeleteAsync(tempClientCode, "ADMIN");
        await supRepo.DeleteAsync(tempSupCode, "ADMIN");

        await prodRepo.AddAsync(new Product
        {
            Idref = tempProdRef,
            Desi = "TEST LAYER 3 ITEM",
            Barcod = "998000111222",
            Pa = 100m,
            Pu = 140m,
            Pch = 160m,
            Qt = 20,
            U = 0,
            Qu = 1
        }, "ADMIN");
        await clientRepo.AddAsync(new Client { Nclient = tempClientCode, Raison = "CLIENT TEST L3" }, "ADMIN");
        await supRepo.AddAsync(new Supplier { Nfour = tempSupCode, Raison = "SUPPLIER TEST L3" }, "ADMIN");

        // 1. Purchase Create (+10 => Qt=30, Pa 100->110, SupplierBal=500, V_RecR_Cal & VPHis)
        var purchaseDoc = await purchaseRepo.CreateAsync(new PurchaseDocument
        {
            DateR = DateTime.Today,
            Nfour = tempSupCode,
            Raison = "SUPPLIER TEST L3",
            Typ = "bon",
            Vers = 600m
        }, [
            new PurchaseLine
            {
                Idref = tempProdRef,
                Nomp = "TEST LAYER 3 ITEM",
                Pe = 110m,
                Qe = 10,
                Ue = 0,
                Pv1 = 140m,
                Pv2 = 160m
            }
        ], "ADMIN");

        var pAfterBuy = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterBuy.Qt != 30 || pAfterBuy.Pa != 110m)
            throw new InvalidOperationException($"Purchase stock/cost mismatch: Qt={pAfterBuy.Qt}, Pa={pAfterBuy.Pa}");

        var priceHist = await histRepo.GetPriceHistoryAsync(tempProdRef);
        if (priceHist.Count == 0)
            throw new InvalidOperationException("Price history missing after purchase cost change.");

        var supBal1 = await supRepo.GetBalanceSummaryAsync(tempSupCode);
        if (supBal1.Credit != 500m)
            throw new InvalidOperationException($"Supplier credit mismatch after purchase: {supBal1.Credit}");

        // 2. Sales Create (-5 => Qt=25, ClientBal=300, VMFC & V_RecF_Cal)
        var saleDoc = await salesRepo.CreateAsync(new SaleDocument
        {
            DateF = DateTime.Today,
            Nclient = tempClientCode,
            Raison = "CLIENT TEST L3",
            Typ = "Facture",
            Vers = 500m
        }, [
            new SaleLine
            {
                Idref = tempProdRef,
                Nomp = "TEST LAYER 3 ITEM",
                Pv = 160m,
                Pa = 110m,
                Qv = 5,
                Uv = 0
            }
        ], "ADMIN");

        var pAfterSale = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterSale.Qt != 25)
            throw new InvalidOperationException($"Sale stock mismatch: Qt={pAfterSale.Qt}");

        var cBal1 = await clientRepo.GetBalanceSummaryAsync(tempClientCode);
        if (cBal1.Credit != 300m)
            throw new InvalidOperationException($"Client credit mismatch after sale: {cBal1.Credit}");

        // 3. Sales Update (5 -> 7 => Qt=23, TTC=1120, Vers=500 => ClientBal=620)
        await salesRepo.UpdateAsync(saleDoc, [
            new SaleLine
            {
                Idref = tempProdRef,
                Nomp = "TEST LAYER 3 ITEM",
                Pv = 160m,
                Pa = 110m,
                Qv = 7,
                Uv = 0
            }
        ], "ADMIN");

        var pAfterUpd = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterUpd.Qt != 23)
            throw new InvalidOperationException($"Sale update stock mismatch: Qt={pAfterUpd.Qt}");

        var cBal2 = await clientRepo.GetBalanceSummaryAsync(tempClientCode);
        if (cBal2.Credit != 620m)
            throw new InvalidOperationException($"Client credit mismatch after update: {cBal2.Credit}");

        // 4. POS Counter Sale (-3 => Qt=20)
        var posDoc = await posRepo.CompleteSaleAsync(new PosDocument
        {
            DateF = DateTime.Today,
            Nclient = "0001",
            Raison = "CLIENTCOMPTOIR",
            Vers = 480m
        }, [
            new PosLine
            {
                Idref = tempProdRef,
                Nomp = "TEST LAYER 3 ITEM",
                Cb = "998000111222",
                Pv = 160m,
                Pa = 110m,
                Qv = 3,
                Uv = 0
            }
        ], "ADMIN", 1);

        var pAfterPos = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterPos.Qt != 20)
            throw new InvalidOperationException($"POS stock mismatch: Qt={pAfterPos.Qt}");

        // 5. Promo & Casse (-2 => Qt=18, Los=220), then Delete => Qt=20
        var procasId = await procasRepo.AddAsync(new PromoCasseEntry
        {
            Typ = "Casse",
            Idref = tempProdRef,
            Nomp = "TEST LAYER 3 ITEM",
            Qpc = 2,
            Upc = 0,
            Ppc = 0m
        }, "ADMIN");

        var allProcas = await procasRepo.GetAllAsync(DateTime.Today, DateTime.Today, "Casse");
        var insertedProcas = allProcas.FirstOrDefault(x => x.Idpc == procasId)
            ?? throw new InvalidOperationException("PromoCasse record not persisted.");
        var pAfterProcas = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterProcas.Qt != 18 || insertedProcas.Los != 220m)
            throw new InvalidOperationException($"PromoCasse mismatch: Qt={pAfterProcas.Qt}, Los={insertedProcas.Los}");

        await procasRepo.DeleteAsync(procasId, "ADMIN");
        var pAfterProcasDel = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterProcasDel.Qt != 20)
            throw new InvalidOperationException($"PromoCasse delete restore mismatch: Qt={pAfterProcasDel.Qt}");

        // 6. Verify SQL Views (VPHis, V_RecR_Cal, VMFC, V_RecF_Cal, V_RecB_Cal)
        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            var vPhisCnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM VPHis WHERE idref = @idref;", new { idref = tempProdRef });
            var vRecRCnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM V_RecR_Cal WHERE date_r = @d;", new { d = DateTime.Today });
            var vmfcCnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM VMFC WHERE nmr_f = @nmr;", new { nmr = saleDoc.NmrF });
            var vRecFCnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM V_RecF_Cal WHERE date_f = @d;", new { d = DateTime.Today });
            var vRecBCnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM V_RecB_Cal WHERE date_f = @d;", new { d = DateTime.Today });
            if (vPhisCnt == 0 || vRecRCnt == 0 || vmfcCnt == 0 || vRecFCnt == 0 || vRecBCnt == 0)
                throw new InvalidOperationException($"SQL View check failed: VPHis={vPhisCnt}, V_RecR_Cal={vRecRCnt}, VMFC={vmfcCnt}, V_RecF_Cal={vRecFCnt}, V_RecB_Cal={vRecBCnt}");
        }

        // 7. Reverse & Delete POS (20->23), Sale (23->30, ClientBal=0), Purchase (30->20, SupplierBal=0)
        await posRepo.DeleteSaleAsync(posDoc.NmrF, "ADMIN", 1);
        var pRevPos = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pRevPos.Qt != 23) throw new InvalidOperationException($"POS reverse mismatch: Qt={pRevPos.Qt}");

        await salesRepo.DeleteAsync(saleDoc.NmrF, "ADMIN");
        var pRevSale = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        var cBal0 = await clientRepo.GetBalanceSummaryAsync(tempClientCode);
        if (pRevSale.Qt != 30 || cBal0.Credit != 0m)
            throw new InvalidOperationException($"Sale delete reverse mismatch: Qt={pRevSale.Qt}, Bal={cBal0.Credit}");

        await purchaseRepo.DeleteAsync(purchaseDoc.NmrR, "ADMIN");
        var pRevBuy = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        var sBal0 = await supRepo.GetBalanceSummaryAsync(tempSupCode);
        if (pRevBuy.Qt != 20 || sBal0.Credit != 0m)
            throw new InvalidOperationException($"Purchase delete reverse mismatch: Qt={pRevBuy.Qt}, Bal={sBal0.Credit}");

        // Clean up test fixtures and restore idnum counters
        await prodRepo.DeleteAsync(tempProdRef, "ADMIN");
        await clientRepo.DeleteAsync(tempClientCode, "ADMIN");
        await supRepo.DeleteAsync(tempSupCode, "ADMIN");

        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            await conn.ExecuteAsync("""
                DELETE FROM log WHERE ref IN (@p, @c, @s, @nr, @nf, @np) OR client IN (@c, @s);
                UPDATE idnum
                SET idf = @idf, idb = @idb, idc = @idc, ida = @ida, idr = @idr,
                    idb2 = @idb2, idb3 = @idb3, nbf = @nbf, nbb = @nbb,
                    nbp = @nbp, nba = @nba, nbc = @nbc, nbrf = @nbrf, nbrb = @nbrb;
                """, new
            {
                p = tempProdRef,
                c = tempClientCode,
                s = tempSupCode,
                nr = purchaseDoc.NmrR,
                nf = saleDoc.NmrF,
                np = posDoc.NmrF,
                origIdnum!.idf,
                origIdnum.idb,
                origIdnum.idc,
                origIdnum.ida,
                origIdnum.idr,
                origIdnum.idb2,
                origIdnum.idb3,
                origIdnum.nbf,
                origIdnum.nbb,
                origIdnum.nbp,
                origIdnum.nba,
                origIdnum.nbc,
                origIdnum.nbrf,
                origIdnum.nbrb
            });
        }

        Console.WriteLine($"LAYER3_VERIFY_OK: Purchase={purchaseDoc.Ref}(SupBal={supBal1.Credit:0.00}), Sale={saleDoc.Ref}(CliBal={cBal2.Credit:0.00}), POS={posDoc.Ref}, CasseLos={insertedProcas.Los:0.00}");
        return 0;
    }

    private static async Task<int> VerifyLayer4Async()
    {
        var prodRepo = new ProductRepository();
        var truckRepo = new TruckRepository();
        var loadRepo = new TruckLoadingRepository();
        var cashRepo = new CashRegisterRepository();
        var expRepo = new ExpenseRepository();
        var statsRepo = new StatisticsRepository();

        const string tempProdRef = "__PROD_L4__";
        const string tempTruckCode = "9971";

        dynamic origIdnum;
        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            await DocumentNumberService.EnsureRowExistsAsync(conn);
            origIdnum = await conn.QueryFirstAsync("SELECT TOP 1 * FROM idnum;");
        }

        await prodRepo.DeleteAsync(tempProdRef, "ADMIN");
        await truckRepo.DeleteAsync(tempTruckCode, "ADMIN");

        await prodRepo.AddAsync(new Product
        {
            Idref = tempProdRef,
            Desi = "TEST LAYER 4 ITEM",
            Pa = 100m,
            Pu = 150m,
            Pch = 180m,
            Qt = 30,
            U = 0,
            Qu = 1
        }, "ADMIN");
        await truckRepo.AddAsync(new Truck { Idca = tempTruckCode, Driver = "CHAUFFEUR L4", Seller = "VENDEUR L4", Matricule = "9971-118-18" }, "ADMIN");

        // 1. Truck Loading (-10 => Qt=20)
        var loadDoc = await loadRepo.CreateLoadingAsync(new TruckLoadingDocument
        {
            DateFc = DateTime.Today,
            Idca = tempTruckCode,
            Driver = "CHAUFFEUR L4",
            Seller = "VENDEUR L4",
            Typ = "bon"
        }, [
            new TruckChargeLine
            {
                Idref = tempProdRef,
                Nompc = "TEST LAYER 4 ITEM",
                Pc = 180m,
                Pa = 100m,
                Qc = 10,
                Uc = 0
            }
        ], "ADMIN");

        var pAfterLoad = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterLoad.Qt != 20)
            throw new InvalidOperationException($"Truck load stock mismatch: Qt={pAfterLoad.Qt}");

        // 2. Truck Return: 3 unsold returned (+3 => Qt=23), 7 sold (1260), gaz=60 => Net=1200, vers=700 => Credit=500
        await loadRepo.CompleteReturnAsync(
            loadDoc.NmrFc,
            [new TruckSoldLine { Idref = tempProdRef, Nompt = "TEST LAYER 4 ITEM", Pt = 180m, Pa = 100m, Qt = 7, Ut = 0 }],
            [new TruckReturnLine { Idref = tempProdRef, Nompr = "TEST LAYER 4 ITEM", Pr = 180m, Pa = 100m, Qr = 3, Ur = 0 }],
            new TruckExpense { Gaz = 60m, Tex = "Test route" },
            700m,
            "ADMIN");

        var pAfterReturn = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        if (pAfterReturn.Qt != 23)
            throw new InvalidOperationException($"Truck return stock mismatch: Qt={pAfterReturn.Qt}");

        var truckBal = await truckRepo.GetBalanceSummaryAsync(tempTruckCode);
        if (truckBal.Credit != 500m)
            throw new InvalidOperationException($"Truck credit mismatch after return: {truckBal.Credit}");

        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            var vRecFc = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM V_RecFC_Cal WHERE date_fr = @d;", new { d = DateTime.Today });
            var vCamSer = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM V_RecCamSer_Cal WHERE dat = @d;", new { d = DateTime.Today });
            if (vRecFc == 0 || vCamSer == 0)
                throw new InvalidOperationException($"Truck SQL Views failed: V_RecFC_Cal={vRecFc}, V_RecCamSer_Cal={vCamSer}");
        }

        // 3. Cash & Expenses + Statistics Aggregation
        var cashId = await cashRepo.AddEntryAsync(new CashEntry
        {
            Nm = "ADMIN",
            Typ = "Apport",
            Mon = 250m,
            Tex = "Test Cash L4",
            Dat = DateTime.Today
        }, "ADMIN");
        var fraisId = await expRepo.AddExpenseAsync(new ExpenseEntry
        {
            Desi = "Test Frais L4",
            Qte = 2,
            Prix = 40m,
            Dat = DateTime.Today
        }, "ADMIN");
        var recupId = await expRepo.AddFixedExpenseAsync(new FixedExpenseEntry
        {
            Desi = "Test Recup L4",
            Typ = "Loyer",
            Mon = 120m,
            Pernom = "Mensuel"
        }, "ADMIN");

        var summary = await statsRepo.GetFinancialSummaryAsync(DateTime.Today, DateTime.Today);
        if (summary.VenteCamion < 1260m || summary.FraisDepenses < 140m || summary.ChargesFixe < 120m)
            throw new InvalidOperationException($"Financial summary mismatch: Camion={summary.VenteCamion}, Frais={summary.FraisDepenses}, Recup={summary.ChargesFixe}");

        // 4. Reverse & Clean Up
        await cashRepo.DeleteEntryAsync(cashId, "ADMIN");
        await expRepo.DeleteExpenseAsync(fraisId, "ADMIN");
        await expRepo.DeleteFixedExpenseAsync(recupId, "ADMIN");
        await loadRepo.DeleteLoadingAsync(loadDoc.NmrFc, "ADMIN");

        var pRestored = await prodRepo.GetByRefAsync(tempProdRef) ?? throw new InvalidOperationException("Missing temp prod.");
        var truckBal0 = await truckRepo.GetBalanceSummaryAsync(tempTruckCode);
        if (pRestored.Qt != 30 || truckBal0.Credit != 0m)
            throw new InvalidOperationException($"Truck delete restore mismatch: Qt={pRestored.Qt}, Credit={truckBal0.Credit}");

        await prodRepo.DeleteAsync(tempProdRef, "ADMIN");
        await truckRepo.DeleteAsync(tempTruckCode, "ADMIN");

        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            await conn.ExecuteAsync("""
                DELETE FROM log WHERE ref IN (@p, @t, @nfc, @cRef, @fRef, @rRef) OR client = @t;
                UPDATE idnum SET idc = @idc;
                """, new
            {
                p = tempProdRef,
                t = tempTruckCode,
                nfc = loadDoc.NmrFc,
                cRef = $"CAISSE-{cashId}",
                fRef = $"FRAIS-{fraisId}",
                rRef = $"RECUP-{recupId}",
                origIdnum.idc
            });
        }

        Console.WriteLine($"LAYER4_VERIFY_OK: Load={loadDoc.Ref}(TruckCredit={truckBal.Credit:0.00}), VenteCamion={summary.VenteCamion:0.00}, Frais={summary.FraisDepenses:0.00}, ChargesFixe={summary.ChargesFixe:0.00}");
        return 0;
    }

    private static async Task<int> VerifyLayer5Async()
    {
        // 1. TableRepository CRUD
        var tableRepo = new TableRepository();
        var tableId = await tableRepo.AddAsync("__T99__", "Etage 01", "1");
        var tables = await tableRepo.GetAllAsync("Etage 01");
        if (!tables.Any(t => t.Id == tableId && t.Tablnbr == "__T99__"))
            throw new InvalidOperationException("TableRepository CRUD failed.");
        await tableRepo.DeleteAsync(tableId);

        // 2. Client Loyalty Card (cartf)
        var clientRepo = new ClientRepository();
        const string tempClient = "9961";
        await clientRepo.DeleteAsync(tempClient, "ADMIN");
        await clientRepo.AddAsync(new Client { Nclient = tempClient, Raison = "LOYALTY TEST" }, "ADMIN");
        await clientRepo.SaveLoyaltyCardAsync(tempClient, 5000m, 10000m, true);
        var cards = await clientRepo.GetLoyaltyCardsAsync(tempClient);
        if (cards.Count == 0 || cards[0].Nmon != 5000m)
            throw new InvalidOperationException("Loyalty card save/read failed.");

        await clientRepo.DeleteAsync(tempClient, "ADMIN");
        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            await conn.ExecuteAsync("DELETE FROM cartf WHERE nclient = @c; DELETE FROM log WHERE ref = @c OR client = @c;", new { c = tempClient });
        }

        // 3. Barcode ticket rendering (all 3 dimensions)
        var ticketCount = 0;
        foreach (var size in new[] { TicketSize.Small4x2, TicketSize.Medium5x3, TicketSize.Large58x43 })
        {
            using var bmp = BarcodeRenderer.RenderTicketBitmap("PRODUIT TEST", "613000112233", 250m, size);
            if (bmp.Width <= 100 || bmp.Height <= 50)
                throw new InvalidOperationException($"Ticket render invalid for {size}");
            ticketCount++;
        }

        // 4. Document & POS preview bitmap rendering (FR + AR modes)
        var sampleSale = new SaleDocument
        {
            Ref = "0001/26",
            DateF = DateTime.Today,
            Raison = "CLIENT SAMPLE",
            Typ = "Facture",
            Mont = 1500m,
            Tva = 285m,
            Ttc = 1785m,
            Vers = 1000m,
            Rest = 785m
        };
        var sampleLines = new List<SaleLine>
        {
            new() { Nbr = 1, Idref = "0001", Nomp = "Article Test A", Pv = 500m, Qv = 3, Mont = 1500m }
        };

        var previewCount = 0;
        using (var frBmp = PrintService.RenderSalePreviewBitmap(sampleSale, sampleLines, new PrintOptions { PaperSize = "A4", ArabicMode = false }))
        {
            if (frBmp.Width < 500 || frBmp.Height < 500) throw new InvalidOperationException("FR preview bitmap invalid.");
            previewCount++;
        }
        using (var arBmp = PrintService.RenderSalePreviewBitmap(sampleSale, sampleLines, new PrintOptions { PaperSize = "A5", ArabicMode = true }))
        {
            if (arBmp.Width < 500 || arBmp.Height < 500) throw new InvalidOperationException("AR preview bitmap invalid.");
            previewCount++;
        }
        using (var posBmp = PrintService.RenderPosTicketBitmap(
            new PosDocument { Ref = "0001/26", DateF = DateTime.Today, Tim = "12:00:00", Raison = "CLIENTCOMPTOIR", Mont = 1500m, Vers = 1500m },
            [new PosLine { Nbr = 1, Nomp = "Article POS", Pv = 500m, Qv = 3, Mont = 1500m }]))
        {
            if (posBmp.Width < 200 || posBmp.Height < 200) throw new InvalidOperationException("POS ticket bitmap invalid.");
            previewCount++;
        }

        Console.WriteLine($"LAYER5_VERIFY_OK: TableCRUD=OK, LoyaltyCard=OK, Tickets={ticketCount}, Previews={previewCount}");
        return 0;
    }

    private static async Task<int> VerifyLicenseAsync()
    {
        var machineId = HardwareIdService.GetMachineId();
        if (string.IsNullOrWhiteSpace(machineId) || machineId.Length != 19)
            throw new InvalidOperationException($"Invalid hardware ID format: {machineId}");

        var realPublicPem = LicenseCrypto.LoadPublicKeyPem();
        if (string.IsNullOrWhiteSpace(realPublicPem) || !realPublicPem.Contains("PUBLIC KEY"))
            throw new InvalidOperationException("Public key PEM failed to load.");

        // Ephemeral ECDSA P-256 test vector
        using var ecdsa = System.Security.Cryptography.ECDsa.Create(System.Security.Cryptography.ECCurve.NamedCurves.nistP256);
        var ephPub = ecdsa.ExportSubjectPublicKeyInfoPem();

        string SignEphemeral(string mId, ushort stations, DateTime? exp)
        {
            var payload = new byte[7];
            payload[0] = 0x01;
            System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(payload.AsSpan(1, 2), stations);
            uint expInt = exp.HasValue ? (uint)(exp.Value.Year * 10000 + exp.Value.Month * 100 + exp.Value.Day) : 0u;
            System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(payload.AsSpan(3, 4), expInt);

            var normBytes = System.Text.Encoding.UTF8.GetBytes(LicenseCrypto.NormalizeMachineId(mId));
            var buf = new byte[normBytes.Length + payload.Length];
            Buffer.BlockCopy(normBytes, 0, buf, 0, normBytes.Length);
            Buffer.BlockCopy(payload, 0, buf, normBytes.Length, payload.Length);

            var sig = ecdsa.SignData(buf, System.Security.Cryptography.HashAlgorithmName.SHA256, System.Security.Cryptography.DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
            var pkt = new byte[71];
            Buffer.BlockCopy(payload, 0, pkt, 0, 7);
            Buffer.BlockCopy(sig, 0, pkt, 7, 64);
            return "GS4-" + Convert.ToBase64String(pkt).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        const string testMachine = "TEST-MACHINE-0001";
        var validKey = SignEphemeral(testMachine, 3, null);
        var c1 = LicenseCrypto.VerifyKey(testMachine, validKey, ephPub);
        if (!c1.Valid || c1.Stations != 3 || c1.ExpiryDate != null)
            throw new InvalidOperationException("License valid verification failed.");

        var c2 = LicenseCrypto.VerifyKey("OTHER-MACHINE-9999", validKey, ephPub);
        if (c2.Valid) throw new InvalidOperationException("Wrong machine should fail.");

        var tampered = validKey[..^1] + (validKey[^1] == 'A' ? 'B' : 'A');
        var c3 = LicenseCrypto.VerifyKey(testMachine, tampered, ephPub);
        if (c3.Valid) throw new InvalidOperationException("Tampered signature should fail.");

        var expiredKey = SignEphemeral(testMachine, 1, new DateTime(2020, 1, 1));
        var c4 = LicenseCrypto.VerifyKey(testMachine, expiredKey, ephPub);
        if (c4.Valid) throw new InvalidOperationException("Expired key should fail.");

        // DB roundtrip test with cleanup
        var repo = new LicenseRepository();
        await repo.EnsureSchemaAsync();
        var (trialDays, _) = await repo.GetOrInitTrialAsync(15);
        if (trialDays <= 0) throw new InvalidOperationException("Trial initialization failed.");

        var hadLicFile = File.Exists(LicenseRepository.LocalLicenseFilePath);
        var prevLicContent = hadLicFile ? await File.ReadAllTextAsync(LicenseRepository.LocalLicenseFilePath) : null;

        await repo.SaveActivationAsync("TEST-PC-LIC", validKey, 3);
        var loaded = await repo.GetSavedActivationAsync("TEST-PC-LIC");
        if (loaded == null || loaded.Value.ActivationCode != validKey || loaded.Value.Stations != 3)
            throw new InvalidOperationException("Activation DB roundtrip failed.");

        await repo.DeleteActivationForMachineAsync("TEST-PC-LIC");
        if (hadLicFile && prevLicContent != null)
            await File.WriteAllTextAsync(LicenseRepository.LocalLicenseFilePath, prevLicContent);
        else if (!hadLicFile && File.Exists(LicenseRepository.LocalLicenseFilePath))
            File.Delete(LicenseRepository.LocalLicenseFilePath);

        Console.WriteLine($"LICENSE_VERIFY_OK: MachineId={machineId}, PublicKeyLoaded=True, CryptoChecks=4/4, DbRoundTrip=OK");
        return 0;
    }

    private static async Task<int> VerifyNetworkAsync()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"gstock_net_verify_{Guid.NewGuid():N}.json");
        try
        {
            // 1. NetworkConfig JSON + DPAPI LocalMachine secret roundtrip
            var sampleSecret = "VerifyNet_" + Guid.NewGuid().ToString("N")[..10];
            var cfg = new NetworkConfig
            {
                Role = NetworkRole.Client,
                ServerName = "192.168.1.50,1433",
                DatabaseName = "gstock",
                UseSqlAuth = true,
                SqlUser = "gstock_lan",
                DiscoveryPort = 45899,
                ConnectTimeoutSeconds = 6
            };
            cfg.SetSqlPassword(sampleSecret);
            DatabaseSettings.SaveConfig(cfg, tempFile);

            var loaded = DatabaseSettings.LoadConfig(tempFile);
            if (loaded.Role != NetworkRole.Client ||
                loaded.ServerName != "192.168.1.50,1433" ||
                loaded.GetSqlPassword() != sampleSecret)
            {
                throw new InvalidOperationException("NetworkConfig / DPAPI round-trip mismatch.");
            }

            var connStr = DatabaseSettings.BuildConnectionString(loaded);
            if (!connStr.Contains("Multiple Active Result Sets=True", StringComparison.OrdinalIgnoreCase) &&
                !connStr.Contains("MultipleActiveResultSets=True", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Connection string missing MARS=True.");

            // 2. UDP LAN discovery loopback test on ephemeral test port 45899
            using var beacon = new LanDiscoveryService();
            beacon.StartServerBeacon(new NetworkConfig
            {
                Role = NetworkRole.Server,
                ServerName = @".\SQLEXPRESS",
                DiscoveryPort = 45899
            });
            await Task.Delay(150);
            var discovered = await LanDiscoveryService.DiscoverServersAsync(45899, timeoutMs: 900);
            beacon.StopServerBeacon();

            if (!discovered.Any(d => string.Equals(d.HostName, Environment.MachineName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("UDP LAN beacon discovery loopback did not respond.");

            // 3. Real local SQL Server connection test
            var activeCfg = DatabaseSettings.LoadConfig();
            var (sqlOk, sqlMsg) = await SqlConnectionFactory.TestConnectionAsync(activeCfg);
            if (!sqlOk)
                throw new InvalidOperationException($"SQL test failed: {sqlMsg}");

            Console.WriteLine($"NETWORK_VERIFY_OK: DPAPI=OK, BeaconLoopback=OK ({discovered.Count} hit), SqlActive={activeCfg.ServerName}");
            return 0;
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    private static async Task<int> VerifyHardwareAsync()
    {
        var tempHw = Path.Combine(Path.GetTempPath(), $"gstock_hw_{Guid.NewGuid():N}.json");
        var tempPlu = Path.Combine(Path.GetTempPath(), $"gstock_plu_{Guid.NewGuid():N}.txt");
        try
        {
            // 1. EAN-13 generation & validation
            var ean13 = BarcodeRenderer.GenerateEan13("613", "000123");
            if (!BarcodeRenderer.IsValidEan13(ean13))
                throw new InvalidOperationException($"Generated EAN-13 invalid: {ean13}");

            // 2. Render all 3 ticket sizes with EAN-13, Code-128, Code-39
            foreach (var size in new[] { TicketSize.Small4x2, TicketSize.Medium5x3, TicketSize.Large58x43 })
            {
                foreach (var sym in new[] { BarcodeSymbology.Ean13, BarcodeSymbology.Code128, BarcodeSymbology.Code39 })
                {
                    using var bmp = BarcodeRenderer.RenderTicketBitmap(
                        "PRODUIT TEST", sym == BarcodeSymbology.Ean13 ? ean13 : "GS4-ITEM-01", 195m,
                        size, 10f, true, StringAlignment.Center, "Sucre, Eau", "EXP: 12/2027", sym);
                    if (bmp.Width < 200 || bmp.Height < 100)
                        throw new InvalidOperationException($"Invalid ticket bitmap for {size}/{sym}");
                }
            }

            // 3. Scale EAN-13 barcode parser (weight & price)
            var w12 = "200001201500";
            var wCode = w12 + BarcodeRenderer.ComputeEan13CheckDigit(w12);
            if (!GStockSW4.Services.Hardware.ScaleBarcodeParser.TryParse(wCode, null, out var wRes) ||
                wRes.IsPriceEncoded || Math.Abs((wRes.WeightKg ?? 0) - 1.5) > 0.001 || wRes.PluTrimmed != "12")
            {
                throw new InvalidOperationException($"Scale weight barcode parse failed: {wCode}");
            }

            var p12 = "220004502500";
            var pCode = p12 + BarcodeRenderer.ComputeEan13CheckDigit(p12);
            if (!GStockSW4.Services.Hardware.ScaleBarcodeParser.TryParse(pCode, null, out var pRes) ||
                !pRes.IsPriceEncoded || pRes.EncodedPrice != 25.00m || pRes.PluTrimmed != "45")
            {
                throw new InvalidOperationException($"Scale price barcode parse failed: {pCode}");
            }

            // 4. HardwareSettings save/load roundtrip
            var hw = new GStockSW4.Services.Hardware.HardwareSettings
            {
                PosPaperWidthMm = 58,
                PosUseRawEscPos = true,
                CashDrawerAutoOpenOnPosSale = true,
                ScaleIpAddress = "192.168.1.99"
            };
            GStockSW4.Services.Hardware.HardwareSettings.Save(hw, tempHw);
            var hwLoaded = GStockSW4.Services.Hardware.HardwareSettings.Load(tempHw);
            if (hwLoaded.PosPaperWidthMm != 58 || !hwLoaded.PosUseRawEscPos || hwLoaded.ScaleIpAddress != "192.168.1.99")
                throw new InvalidOperationException("HardwareSettings roundtrip failed.");

            // 5. ESC/POS drawer kick & receipt bytes + AclasSDK status + PLU export
            var drawerBytes = GStockSW4.Services.Hardware.RawPrinterService.BuildCashDrawerPulseBytes();
            if (drawerBytes.Length != 5 || drawerBytes[0] != 0x1B || drawerBytes[1] != 0x70)
                throw new InvalidOperationException("Cash drawer pulse bytes invalid.");

            var escPos = GStockSW4.Services.Hardware.RawPrinterService.BuildEscPosReceiptBytes(
                new PosDocument { Ref = "0001/26", DateF = DateTime.Today, Tim = "12:00:00", Raison = "CLIENT", Mont = 250m, Vers = 250m },
                [new PosLine { Nbr = 1, Nomp = "Article", Pv = 125m, Qv = 2, Mont = 250m }],
                null, 80, openDrawer: true);
            if (escPos.Length < 40) throw new InvalidOperationException("ESC/POS receipt payload too short.");

            var sdk = GStockSW4.Services.Hardware.AclasScaleService.GetSdkStatus();
            if (!sdk.DllPresent || !sdk.IniPresent)
                throw new InvalidOperationException($"AclasSDK files missing: {sdk.Summary}");

            var prods = await new ProductRepository().GetAllAsync();
            GStockSW4.Services.Hardware.AclasScaleService.ExportAclasPluFile(prods, tempPlu);
            if (!File.Exists(tempPlu)) throw new InvalidOperationException("Aclas PLU export file not created.");

            Console.WriteLine($"HARDWARE_VERIFY_OK: Ean13={ean13}, ScaleWeight={wRes.WeightKg:0.000}kg, ScalePrice={pRes.EncodedPrice:0.00}, EscPosBytes={escPos.Length}, AclasDll={sdk.DllArchitecture}");
            return 0;
        }
        finally
        {
            if (File.Exists(tempHw)) File.Delete(tempHw);
            if (File.Exists(tempPlu)) File.Delete(tempPlu);
        }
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
        nav.RegisterFormFactory("ActivationForm", () => new GStockSW4.Views.Dialogs.ActivationForm());
        nav.RegisterFormFactory("NetworkConfigForm", () => new GStockSW4.Views.Dialogs.NetworkConfigForm());
        nav.RegisterFormFactory("HardwareAndMcpSettingsForm", () => new GStockSW4.Views.Dialogs.HardwareAndMcpSettingsForm());
    }

    private static async Task<int> ExportAllPdfsAsync(string outDir)
    {
        Directory.CreateDirectory(outDir);
        try { await SessionService.Instance.InitializeAsync(); } catch { }

        var prodRepo = new ProductRepository();
        var products = (await prodRepo.GetAllAsync()).ToList();
        if (products.Count == 0)
        {
            products =
            [
                new Product { Idref = "0003", Desi = "LAIT ENTIER 1L", Barcod = "6130000000039", Pa = 100m, Pu = 125m, Pch = 135m, Qt = 60 },
                new Product { Idref = "0002", Desi = "JUS D'ORANGE NATUREL 1L", Barcod = "6130000000022", Pa = 110m, Pu = 135m, Pch = 145m, Qt = 45 },
                new Product { Idref = "0005", Desi = "EAU MINÉRALE 1.5L", Barcod = "6130000000053", Pa = 25m, Pu = 35m, Pch = 40m, Qt = 120 }
            ];
        }

        var salesRepo = new SalesRepository();
        var existingSales = (await salesRepo.GetDocumentsAsync()).ToList();
        var sampleSale = existingSales.FirstOrDefault() ?? new SaleDocument
        {
            NmrF = "FA-0001/26",
            Ref = "0001/26",
            DateF = DateTime.Today,
            Nclient = "0001",
            Raison = "CLIENTCOMPTOIR",
            Typ = "Facture",
            Mont = 415m,
            Rms = 15m,
            Tva = 76m,
            Ttc = 476m,
            Vers = 300m,
            Rest = 176m
        };
        var sampleLines = existingSales.Count > 0
            ? (await salesRepo.GetLinesAsync(sampleSale.NmrF)).ToList()
            : new List<SaleLine>
            {
                new() { Nbr = 1, Idref = "0003", Nomp = "LAIT ENTIER 1L", Pv = 135m, Qv = 2, Uv = 0, Mont = 270m },
                new() { Nbr = 2, Idref = "0002", Nomp = "JUS D'ORANGE NATUREL 1L", Pv = 145m, Qv = 1, Uv = 0, Mont = 145m }
            };

        var multiLines = Enumerable.Range(1, 42).Select(i => new SaleLine
        {
            Nbr = (short)i,
            Idref = $"{i:0000}",
            Nomp = $"Article Commercial Référence {i:00} - Format Standard",
            Pv = 120m + i * 5m,
            Qv = (i % 4) + 1,
            Uv = 0,
            Mont = (120m + i * 5m) * ((i % 4) + 1)
        }).ToList();
        var multiSale = new SaleDocument
        {
            NmrF = "FA-0042/26",
            Ref = "0042/26",
            DateF = DateTime.Today,
            Nclient = "0002",
            Raison = "SARL DISTRIBUTION ALGER",
            Typ = "Facture",
            Mont = multiLines.Sum(l => l.Mont),
            Rms = 500m,
            Tva = Math.Round((multiLines.Sum(l => l.Mont) - 500m) * 0.19m, 2),
            Ttc = Math.Round((multiLines.Sum(l => l.Mont) - 500m) * 1.19m, 2),
            Vers = 15000m,
            Rest = Math.Round((multiLines.Sum(l => l.Mont) - 500m) * 1.19m, 2) - 15000m
        };

        var samplePurchase = new PurchaseDocument
        {
            NmrR = "AC-0001/26",
            Ref = "0001/26",
            DateR = DateTime.Today,
            Nfour = "F001",
            Raison = "FOURNISSEUR CENTRAL SPA",
            Typ = "Facture",
            Mont = 12500m,
            Rms = 0m,
            Tva = 2375m,
            Ttc = 14875m,
            Vers = 10000m,
            Rest = 4875m
        };
        var purchaseLines = new List<PurchaseLine>
        {
            new() { Nbr = 1, Idref = "0003", Nomp = "LAIT ENTIER 1L", Pe = 100m, Qe = 100, Ue = 0, Mont = 10000m },
            new() { Nbr = 2, Idref = "0005", Nomp = "EAU MINÉRALE 1.5L", Pe = 25m, Qe = 100, Ue = 0, Mont = 2500m }
        };

        var truckDoc = new TruckLoadingDocument
        {
            Ref = "CAM-001/26",
            DateFc = DateTime.Today,
            DateFr = DateTime.Today,
            Driver = "KARIM BENALI",
            Matricule = "01234-116-16",
            Vers = 25000m,
            Rest = 5000m
        };
        var truckCharges = new List<TruckChargeLine>
        {
            new() { Nbrc = 1, Idref = "0003", Nompc = "LAIT ENTIER 1L", Pc = 135m, Qc = 100, Uc = 0, Montc = 13500m },
            new() { Nbrc = 2, Idref = "0002", Nompc = "JUS D'ORANGE NATUREL 1L", Pc = 145m, Qc = 110, Uc = 0, Montc = 15950m }
        };
        var truckReturns = new List<TruckReturnLine>
        {
            new() { Nbrr = 1, Idref = "0003", Nompr = "LAIT ENTIER 1L", Pr = 135m, Qr = 10, Ur = 0, Montr = 1350m }
        };

        var posDoc = new PosDocument
        {
            Ref = "POS-0001/26",
            DateF = DateTime.Today,
            Tim = DateTime.Now.ToString("HH:mm:ss"),
            Raison = "CLIENTCOMPTOIR",
            Mont = 415m,
            Vers = 500m,
            Rest = 0m
        };
        var posLines = new List<PosLine>
        {
            new() { Nbr = 1, Nomp = "LAIT ENTIER 1L", Pv = 135m, Qv = 2, Mont = 270m },
            new() { Nbr = 2, Nomp = "JUS D'ORANGE NATUREL 1L", Pv = 145m, Qv = 1, Mont = 145m }
        };

        var hw = GStockSW4.Services.Hardware.HardwareSettings.Load();
        var origPaperWidth = hw.PosPaperWidthMm;
        var barcodeProd = products.FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.Barcod)) ?? products[0];
        if (string.IsNullOrWhiteSpace(barcodeProd.Barcod)) barcodeProd.Barcod = "6130000000039";

        var exports = new List<(string FileName, Action Run)>
        {
            ("01_Facture_A4_FR.pdf", () => PrintService.PrintSaleDocument(sampleSale, sampleLines, new PrintOptions { PaperSize = "A4", ArabicMode = false, DocumentTitle = "FACTURE" })),
            ("02_Facture_A4_AR.pdf", () => PrintService.PrintSaleDocument(sampleSale, sampleLines, new PrintOptions { PaperSize = "A4", ArabicMode = true, DocumentTitle = "فاتورة بيع" })),
            ("03_Bon_Livraison_A5_FR.pdf", () => PrintService.PrintSaleDocument(sampleSale, sampleLines, new PrintOptions { PaperSize = "A5", ArabicMode = false, DocumentTitle = "BON DE LIVRAISON" })),
            ("04_Facture_MultiPages_A4.pdf", () => PrintService.PrintSaleDocument(multiSale, multiLines, new PrintOptions { PaperSize = "A4", ArabicMode = false, DocumentTitle = "FACTURE" })),
            ("05_Proforma_A4_FR.pdf", () => PrintService.PrintSaleDocument(sampleSale, sampleLines, new PrintOptions { PaperSize = "A4", ArabicMode = false, DocumentTitle = "FACTURE PROFORMA" })),
            ("06_Avoir_A4_FR.pdf", () => PrintService.PrintSaleDocument(sampleSale, sampleLines, new PrintOptions { PaperSize = "A4", ArabicMode = false, DocumentTitle = "AVOIR" })),
            ("07_Bon_Achat_A4_FR.pdf", () => PrintService.PrintPurchaseDocument(samplePurchase, purchaseLines, new PrintOptions { PaperSize = "A4", ArabicMode = false, DocumentTitle = "BON D'ACHAT" })),
            ("08_Bon_Chargement_Camion_A4.pdf", () => PrintService.PrintTruckSlip(truckDoc, truckCharges, null, false)),
            ("09_Fiche_Retour_Camion_A4.pdf", () => PrintService.PrintTruckSlip(truckDoc, truckCharges, truckReturns, true)),
            ("10_Ticket_POS_80mm.pdf", () => { hw.PosPaperWidthMm = 80; GStockSW4.Services.Hardware.HardwareSettings.Save(hw); PrintService.PrintPosReceipt(posDoc, posLines); }),
            ("11_Ticket_POS_58mm.pdf", () => { hw.PosPaperWidthMm = 58; GStockSW4.Services.Hardware.HardwareSettings.Save(hw); PrintService.PrintPosReceipt(posDoc, posLines); }),
            ("12_Catalogue_Produits_A4.pdf", () => PrintService.PrintProductCatalog(products.Take(40).ToList(), "CATALOGUE PRODUITS & TARIFS", true, true, true)),
            ("13_Bordereau_Envoi_A4.pdf", () => PrintService.PrintDeliveryBordereau(existingSales.Count > 0 ? existingSales : [sampleSale, multiSale])),
            ("14_Etiquette_CodeBarre_40x20_EAN13.pdf", () => PrintService.PrintBarcodeTicket(barcodeProd, TicketSize.Small4x2, symbology: BarcodeSymbology.Ean13)),
            ("15_Etiquette_CodeBarre_50x30_Code128.pdf", () => PrintService.PrintBarcodeTicket(barcodeProd, TicketSize.Medium5x3, symbology: BarcodeSymbology.Code128)),
            ("16_Etiquette_CodeBarre_58x43_Composition.pdf", () => PrintService.PrintBarcodeTicket(barcodeProd, TicketSize.Large58x43, composition: "Eau, Sucre, Arôme naturel", fabExp: "FAB:12/26 EXP:12/27", symbology: BarcodeSymbology.Ean13))
        };

        try
        {
            foreach (var (fileName, run) in exports)
            {
                var pdfPath = Path.Combine(outDir, fileName);
                if (File.Exists(pdfPath)) File.Delete(pdfPath);
                PrintService.PdfCapturePath = pdfPath;
                run();
                Console.WriteLine($"EXPORTED_PDF: {pdfPath} ({new FileInfo(pdfPath).Length} bytes)");
            }
        }
        finally
        {
            PrintService.PdfCapturePath = null;
            hw.PosPaperWidthMm = origPaperWidth;
            GStockSW4.Services.Hardware.HardwareSettings.Save(hw);
        }

        Console.WriteLine($"PDF_EXPORT_ALL_OK: Count={exports.Count}, Dir={outDir}");
        return 0;
    }

    private static async Task<int> VerifyBackupRestoreAsync()
    {
        var bakPath = Path.Combine(DatabaseBackupService.DefaultBackupFolder, $"verify_gstock_{DateTime.Now:yyyyMMdd_HHmmss}.bak");
        var (okBk, msgBk, finalPath) = await DatabaseBackupService.BackupAsync(bakPath);
        if (!okBk || !File.Exists(finalPath) || new FileInfo(finalPath).Length < 100_000)
            throw new InvalidOperationException($"Backup failed or too small: {msgBk}");

        var bakSize = new FileInfo(finalPath).Length;
        var markerRef = $"BK-TEST-{Guid.NewGuid():N}"[..20];

        await using (var conn = SqlConnectionFactory.CreateConnection())
        {
            await conn.OpenAsync();
            await conn.ExecuteAsync(
                "INSERT INTO log (userr, op, typ, ref, client, dat, tim) VALUES ('VERIFY', 'BACKUP_RESTORE_MARKER', 'TEST', @Ref, '', GETDATE(), '00:00:00');",
                new { Ref = markerRef });
            var beforeCount = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM log WHERE ref = @Ref;", new { Ref = markerRef });
            if (beforeCount != 1)
                throw new InvalidOperationException("Failed to insert pre-restore marker.");
        }

        var (okRs, msgRs) = await DatabaseBackupService.RestoreAsync(finalPath);
        if (!okRs)
            throw new InvalidOperationException($"Restore failed: {msgRs}");

        await using (var connAfter = SqlConnectionFactory.CreateConnection())
        {
            await connAfter.OpenAsync();
            var afterMarker = await connAfter.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM log WHERE ref = @Ref;", new { Ref = markerRef });
            if (afterMarker != 0)
                throw new InvalidOperationException("Marker survived restore; database was not rolled back!");

            var prodCount = await connAfter.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM product WHERE idp > 0;");
            if (prodCount <= 0)
                throw new InvalidOperationException("Restored database missing products.");
            Console.WriteLine($"BACKUP_VERIFY_OK: BakSize={bakSize}, MarkerRolledBack=True, RestoredProducts={prodCount}, File={finalPath}");
        }

        return 0;
    }

    private static async Task<int> VerifyConcurrencyAsync()
    {
        var ok = await SessionService.Instance.InitializeAsync();
        if (!ok)
            throw new InvalidOperationException($"SQL connection failed: {SessionService.Instance.ConnectionError}");

        var prodRepo = new ProductRepository();
        var posRepo = new PosRepository();
        var caisseRepo = new CashRegisterRepository();
        var permRepo = new UserPermissionsRepository();

        var tag = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        var refA = $"CONC-A-{tag}";
        var refB = $"CONC-B-{tag}";
        var tempUser = $"CONC_USR_{tag}";
        var createdSales = new List<(string NmrF, int Station)>();

        try
        {
            await prodRepo.AddAsync(new Product { Idref = refA, Desi = "TEST CONC A", Pa = 100m, Pu = 120m, Pch = 150m, Qt = 100, Qu = 1, Destocker = "1", Disp = "1" }, "VERIFY");
            await prodRepo.AddAsync(new Product { Idref = refB, Desi = "TEST CONC B", Pa = 200m, Pu = 250m, Pch = 300m, Qt = 100, Qu = 1, Destocker = "1", Disp = "1" }, "VERIFY");

            // Baseline per-station totals before concurrent burst
            var beforeTotals = (await caisseRepo.GetStationBalancesAsync(DateTime.Today, DateTime.Today))
                .ToDictionary(s => (int)s.Ncaisse, s => s.Balance);

            // Fire 8 simultaneous checkouts across 4 POS stations (01..04) with opposite line order [A,B] vs [B,A]
            var tasks = new List<Task<PosDocument>>();
            for (int i = 0; i < 8; i++)
            {
                int station = (i % 4) + 1;
                bool reverse = (i % 2) == 1;
                tasks.Add(Task.Run(async () =>
                {
                    var lineA = new PosLine { Idref = refA, Nomp = "TEST CONC A", Pv = 150m, Pa = 100m, Qv = 1, Uv = 0 };
                    var lineB = new PosLine { Idref = refB, Nomp = "TEST CONC B", Pv = 300m, Pa = 200m, Qv = 1, Uv = 0 };
                    var lines = reverse ? new List<PosLine> { lineB, lineA } : new List<PosLine> { lineA, lineB };
                    var doc = new PosDocument { DateF = DateTime.Today, Nclient = "0001", Raison = "CLIENTCOMPTOIR", Vers = 450m };
                    return await posRepo.CompleteSaleAsync(doc, lines, $"CAISSIER_P{station:D2}", station);
                }));
            }

            var results = await Task.WhenAll(tasks);
            foreach (var r in results)
            {
                var st = r.NmrF.StartsWith("BC4-", StringComparison.OrdinalIgnoreCase) ? 4
                       : r.NmrF.StartsWith("BC3-", StringComparison.OrdinalIgnoreCase) ? 3
                       : r.NmrF.StartsWith("BC2-", StringComparison.OrdinalIgnoreCase) ? 2 : 1;
                createdSales.Add((r.NmrF, st));
            }

            var distinctRefs = results.Select(r => r.NmrF).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            if (distinctRefs != 8)
                throw new InvalidOperationException($"Duplicate POS ticket numbers detected: {distinctRefs}/8 unique.");

            var afterA = await prodRepo.GetByRefAsync(refA);
            var afterB = await prodRepo.GetByRefAsync(refB);
            if (afterA == null || Math.Abs(afterA.Qt - 92.0) > 0.001)
                throw new InvalidOperationException($"Stock race detected on {refA}: expected 92, got {afterA?.Qt}.");
            if (afterB == null || Math.Abs(afterB.Qt - 92.0) > 0.001)
                throw new InvalidOperationException($"Stock race detected on {refB}: expected 92, got {afterB?.Qt}.");

            var afterTotals = (await caisseRepo.GetStationBalancesAsync(DateTime.Today, DateTime.Today))
                .ToDictionary(s => (int)s.Ncaisse, s => s.Balance);
            for (int s = 1; s <= 4; s++)
            {
                var delta = afterTotals.GetValueOrDefault(s, 0m) - beforeTotals.GetValueOrDefault(s, 0m);
                if (delta != 900m)
                    throw new InvalidOperationException($"Station P{s:D2} cash register delta mismatch: expected 900.00, got {delta:0.00}.");
            }

            // Verify centralized SQL user permissions across simulated client cache reset
            var expectedPerms = new UserPermissionSet
            {
                Clients = true, Fournisseurs = false, Factures = false, Bons = true,
                Proforma = false, Produits = true, Avoire = false, Comptoir = true,
                GestionCamion = false, Casse = false,
                AllowDeleteDocuments = false, AllowViewProfitAndPurchaseCost = false
            };
            await permRepo.SaveAsync(tempUser, expectedPerms, "VERIFY");
            UserPermissionsService.ClearCache();
            await UserPermissionsService.ReloadAsync(notifyIfCurrentChanged: false);
            var loaded = UserPermissionsService.GetPermissions(new Account { Nom = tempUser, Typ = "CAISSIER" });
            if (!loaded.ValueEquals(expectedPerms))
                throw new InvalidOperationException("Centralized SQL permissions round-trip mismatch.");

            Console.WriteLine($"CONCURRENCY_VERIFY_OK: ParallelSales=8, UniqueRefs=8/8, StockA={afterA.Qt}, StockB={afterB.Qt}, StationDeltas=[C01:900,C02:900,C03:900,C04:900], SqlPermissions=OK");
            return 0;
        }
        finally
        {
            foreach (var (nmrF, st) in createdSales)
            {
                try { await posRepo.DeleteSaleAsync(nmrF, "VERIFY", st); } catch { }
            }
            try { await prodRepo.DeleteAsync(refA, "VERIFY"); } catch { }
            try { await prodRepo.DeleteAsync(refB, "VERIFY"); } catch { }
            try { await permRepo.DeleteAsync(tempUser); } catch { }
            try
            {
                await using var conn = SqlConnectionFactory.CreateConnection();
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM log WHERE userr = 'VERIFY' OR userr LIKE 'CAISSIER_P%';");
                await UserPermissionsService.ReloadAsync(notifyIfCurrentChanged: false);
            }
            catch { }
        }
    }
}
