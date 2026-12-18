using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Views.Shell;

namespace GStockSW4.Services;

public sealed record PageCatalogEntry(
    string PageKey,
    int RibbonIndex,
    string Title,
    string Description,
    string[] Aliases);

/// <summary>
/// Thread-safe UI automation & inspection controller over MainForm and open secondary WinForms dialogs.
/// </summary>
public sealed class AgentUiController
{
    public static readonly IReadOnlyList<PageCatalogEntry> PageCatalog =
    [
        new("Accueil", 0, "Accueil / Connexion", "Login and SQL server connection page", ["login", "connexion", "accueil_login"]),
        new("Home", 0, "Tableau de Bord (Home)", "Main KPI dashboard and quick actions", ["home", "dashboard", "accueil", "tableau_de_bord"]),
        new("AdvOfficePage11", 1, "Accueil Ventes", "Sales module landing page", ["vente", "ventes", "sales"]),
        new("AjouteruneCommande", 1, "Nouvelle Vente / Facture / Bon", "Create invoice or delivery note", ["ajouter_vente", "nouvelle_facture", "facture", "bon_livraison", "commande"]),
        new("ModifieruneCommande", 1, "Modifier Vente / Factures", "Search, edit, or delete sales invoices", ["modifier_vente", "liste_ventes", "factures"]),
        new("AdvOfficePage12", 2, "Accueil Produits", "Products module landing page", ["produit", "produits", "products"]),
        new("Ajouterunproduit", 2, "Ajouter un Produit", "Create a new product in catalog", ["ajouter_produit", "nouveau_produit", "add_product"]),
        new("ModifierunProduit", 2, "Modifier un Produit", "Search and edit existing products", ["modifier_produit", "edit_product"]),
        new("AdvOfficePage13", 3, "Accueil Achats", "Purchases module landing page", ["achat", "achats", "purchases"]),
        new("Achat", 3, "Nouvel Achat / Réception", "Create supplier purchase receipt", ["ajouter_achat", "reception", "bon_achat"]),
        new("Modifierachat", 3, "Modifier Achat", "Search, edit, or delete purchase receipts", ["modifier_achat", "liste_achats"]),
        new("AdvOfficePage4", 4, "Promo & Casse", "Record damaged stock or promotional prices", ["promo", "casse", "promo_casse", "procas"]),
        new("AdvOfficePage17", 4, "Charges Fixes (Récup)", "Manage fixed recurring expenses", ["charges", "charges_fixes", "recup"]),
        new("AdvOfficePage16", 5, "Accueil Statistiques", "Financial & commercial analytics landing", ["stats", "statistiques", "analytics"]),
        new("AdvOfficePage18", 5, "Statistiques Produits", "Product-level sales and purchase stats", ["stats_produits", "product_stats"]),
        new("AdvOfficePage19", 5, "Statistiques Clients", "Top clients and credit overview", ["stats_clients", "client_stats", "credits"]),
        new("AdvOfficePage14", 6, "Accueil Camions", "Truck logistics landing page", ["camion", "camions", "trucks"]),
        new("camionges", 6, "Chargement Camion", "Load stock onto delivery truck", ["chargement", "bon_chargement", "load_truck"]),
        new("AdvOfficePage15", 6, "Modifier Chargement Camion", "Edit existing truck loading slips", ["modifier_chargement"]),
        new("AdvOfficePage5", 6, "Retour / Déchargement Camion", "Record truck route sales, returns, and gas", ["retour_camion", "dechargement"]),
        new("AdvOfficePage20", 7, "Détails du Stock", "Detailed stock levels, alerts, and expiration", ["stock", "etat_stock", "stock_details"]),
        new("inventaire", 7, "Inventaire & Valorisation", "Physical stock inventory and financial valuation", ["inventaire", "inventory", "valorisation"]),
        new("AdvOfficePage21", 7, "Magasin / Situation Caisse", "Storefront cash and margin overview", ["magasin", "store"]),
        new("AdvOfficePage22", 7, "Dépenses & Frais", "Daily expenses and operational costs", ["depenses", "frais", "expenses"]),
        new("AdvOfficePage23", 7, "Situation Fournisseurs", "Supplier balances and payments", ["fournisseur", "fournisseurs", "suppliers"]),
        new("AdvOfficePage9", 8, "Administration", "Company profile, users, and DB settings", ["admin", "administration", "parametres"]),
        new("AdvOfficePage24", 8, "Journal des Opérations (Logs)", "Audit trail of system actions", ["logs", "journal", "audit"])
    ];

    private readonly MainForm _mainForm;
    private readonly Dictionary<string, Form> _openForms = new(StringComparer.OrdinalIgnoreCase);

    public AgentUiController(MainForm mainForm)
    {
        _mainForm = mainForm;
    }

    private T OnUi<T>(Func<T> func)
    {
        if (!_mainForm.IsHandleCreated)
            return func();
        if (_mainForm.InvokeRequired)
            return (T)_mainForm.Invoke(func);
        return func();
    }

    private void RunOnUi(Action action)
    {
        if (!_mainForm.IsHandleCreated)
        {
            action();
            return;
        }
        if (_mainForm.InvokeRequired)
        {
            _mainForm.Invoke(action);
            return;
        }
        action();
    }

    public object GetStatus() => OnUi(() =>
    {
        var s = SessionService.Instance;
        var lic = LicenseService.Instance.CurrentStatus;
        PruneClosedForms();
        return new
        {
            appRunning = true,
            machineName = Environment.MachineName,
            authenticated = s.IsAuthenticated,
            user = s.CurrentUser?.Nom ?? string.Empty,
            role = s.CurrentUser?.Typ ?? string.Empty,
            isAdmin = s.IsAdmin,
            licenseState = lic.State.ToString(),
            trialDaysRemaining = lic.TrialDaysRemaining,
            networkRole = s.CurrentNetworkConfig.Role.ToString(),
            serverName = s.ServerName,
            connected = s.IsConnected,
            activePageKey = _mainForm.CurrentPageKey,
            activeRibbonKey = _mainForm.CurrentRibbonKey,
            openForms = _openForms.Keys.ToArray()
        };
    });

    public async Task<object> LoginAsync(string username, string password)
    {
        var repo = new AccountRepository();
        var user = await repo.AuthenticateAsync(username.Trim(), password);
        if (user == null)
            throw new InvalidOperationException("Identifiants incorrects.");

        await SessionService.Instance.SignInAsync(user);
        RunOnUi(() =>
        {
            _mainForm.SelectRibbonAndPage(0, "Home");
            BringMainForward();
        });

        return new
        {
            authenticated = true,
            user = user.Nom,
            role = user.Typ,
            isAdmin = user.IsAdmin,
            activePageKey = "Home"
        };
    }

    public object ListPages() => PageCatalog.Select(p => new
    {
        pageKey = p.PageKey,
        ribbonIndex = p.RibbonIndex,
        title = p.Title,
        description = p.Description,
        aliases = p.Aliases
    }).ToArray();

    public object ListForms() =>
        NavigationService.Instance.RegisteredFormKeys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToArray();

    public object NavigateToPage(string pageKeyOrAlias) => OnUi(() =>
    {
        var resolved = ResolvePage(pageKeyOrAlias)
            ?? throw new InvalidOperationException($"Page ou alias inconnu : '{pageKeyOrAlias}'.");

        _mainForm.SelectRibbonAndPage(resolved.RibbonIndex, resolved.PageKey);
        _mainForm.Refresh();
        BringMainForward();

        return new
        {
            navigated = true,
            pageKey = resolved.PageKey,
            title = resolved.Title,
            activePageKey = _mainForm.CurrentPageKey
        };
    });

    public object OpenForm(string formKey) => OnUi<object>(() =>
    {
        PruneClosedForms();
        if (_openForms.TryGetValue(formKey, out var existing) && !existing.IsDisposed)
        {
            existing.BringToFront();
            existing.Activate();
            return new { formKey, title = existing.Text, alreadyOpen = true };
        }

        var form = NavigationService.Instance.CreateForm(formKey)
            ?? throw new InvalidOperationException($"Formulaire inconnu : '{formKey}'. Utilisez gstock_list_screens pour voir les noms valides.");

        _openForms[formKey] = form;
        form.FormClosed += (_, _) => _openForms.Remove(formKey);
        if (!MainForm.IsHeadlessTestMode)
        {
            form.StartPosition = FormStartPosition.CenterParent;
            form.Show(_mainForm);
            form.BringToFront();
        }
        else
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-32000, -32000);
            form.Show(_mainForm);
        }
        Application.DoEvents();

        return new
        {
            formKey,
            title = form.Text,
            width = form.Width,
            height = form.Height,
            alreadyOpen = false
        };
    });

    public object CloseForm(string? formKey = null) => OnUi<object>(() =>
    {
        PruneClosedForms();
        if (_openForms.Count == 0)
            return new { closed = false, reason = "Aucun formulaire secondaire ouvert." };

        string targetKey = string.IsNullOrWhiteSpace(formKey) ? _openForms.Keys.Last() : formKey;
        if (!_openForms.TryGetValue(targetKey, out var form))
            return new { closed = false, reason = $"Formulaire '{targetKey}' non ouvert." };

        form.Close();
        form.Dispose();
        _openForms.Remove(targetKey);
        return new { closed = true, formKey = targetKey };
    });

    public object InspectActiveUi(string? targetFormKey = null, int maxControls = 120) => OnUi(() =>
    {
        var (targetName, root) = ResolveInspectionRoot(targetFormKey);
        var controls = new List<object>();
        CollectControls(root, controls, maxControls);

        return new
        {
            target = targetName,
            activePageKey = _mainForm.CurrentPageKey,
            controlCount = controls.Count,
            controls
        };
    });

    public object SetControlValue(string controlName, string value, string? targetFormKey = null) => OnUi(() =>
    {
        var (_, root) = ResolveInspectionRoot(targetFormKey);
        var ctrl = FindControlByName(root, controlName)
            ?? throw new InvalidOperationException($"Contrôle '{controlName}' introuvable sur la vue active.");

        switch (ctrl)
        {
            case TextBoxBase tb:
                bool submitEnter = value.EndsWith('\n') || value.EndsWith('\r');
                tb.Text = submitEnter ? value.TrimEnd('\r', '\n') : value;
                if (submitEnter && tb.IsHandleCreated)
                {
                    tb.Focus();
                    PostMessage(tb.Handle, 0x0100, (IntPtr)Keys.Return, IntPtr.Zero);
                }
                break;
            case LookupTextBox ltb:
                bool ltbEnter = value.EndsWith('\n') || value.EndsWith('\r');
                ltb.Text = ltbEnter ? value.TrimEnd('\r', '\n') : value;
                if (ltbEnter)
                {
                    var innerTb = ltb.Controls.OfType<TextBox>().FirstOrDefault();
                    if (innerTb != null && innerTb.IsHandleCreated)
                    {
                        innerTb.Focus();
                        PostMessage(innerTb.Handle, 0x0100, (IntPtr)Keys.Return, IntPtr.Zero);
                    }
                }
                break;
            case ComboBox cb:
                int matchIdx = cb.FindStringExact(value);
                if (matchIdx >= 0) cb.SelectedIndex = matchIdx;
                else cb.Text = value;
                break;
            case CheckBox chk:
                chk.Checked = ParseBool(value);
                break;
            case RadioButton rb:
                rb.Checked = ParseBool(value);
                break;
            case ToggleSwitchControl sw:
                sw.Checked = ParseBool(value);
                break;
            case NumericUpDown num:
                if (!decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d))
                    decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out d);
                num.Value = Math.Clamp(d, num.Minimum, num.Maximum);
                break;
            case DateTimePicker dtp:
                if (!DateTime.TryParse(value, out var dt))
                    throw new InvalidOperationException($"Date invalide : '{value}'.");
                dtp.Value = dt;
                break;
            case DataGridView dgv:
                if (int.TryParse(value, out int rowIdx) && rowIdx >= 0 && rowIdx < dgv.Rows.Count)
                {
                    dgv.ClearSelection();
                    dgv.Rows[rowIdx].Selected = true;
                }
                break;
            default:
                ctrl.Text = value;
                break;
        }

        ctrl.Refresh();
        return new { updated = true, controlName = ctrl.Name, controlType = ctrl.GetType().Name, value };
    });

    public async Task<object> ClickControlAsync(string controlNameOrText, string? targetFormKey = null)
    {
        var info = OnUi(() =>
        {
            var (_, root) = ResolveInspectionRoot(targetFormKey);
            var ctrl = FindControlByName(root, controlNameOrText)
                ?? FindControlByText(root, controlNameOrText)
                ?? throw new InvalidOperationException($"Bouton ou contrôle '{controlNameOrText}' introuvable.");

            if (!ctrl.Enabled)
                throw new InvalidOperationException($"Le contrôle '{ctrl.Name}' est actuellement désactivé.");

            return new { ctrl, name = ctrl.Name, text = ctrl.Text };
        });

        // Dispatch click asynchronously via BeginInvoke so blocking ShowDialog() calls
        // (SuccessMessageForm, QuestionMessageForm, etc.) never deadlock the pipe bridge.
        _mainForm.BeginInvoke(() =>
        {
            if (info.ctrl.IsDisposed) return;
            if (info.ctrl is Button btn)
            {
                btn.PerformClick();
            }
            else
            {
                var onClick = typeof(Control).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic);
                onClick?.Invoke(info.ctrl, [EventArgs.Empty]);
            }
        });

        await Task.Delay(350);

        return OnUi(() =>
        {
            var modal = FindActiveModalForm();
            return new
            {
                clicked = true,
                controlName = info.name,
                text = info.text,
                activePageKey = _mainForm.CurrentPageKey,
                activeModalTitle = modal?.Text ?? string.Empty,
                activeModalType = modal?.GetType().Name ?? string.Empty
            };
        });
    }

    public object ReadGrid(string? gridName = null, int limit = 50, string? targetFormKey = null) => OnUi(() =>
    {
        var (_, root) = ResolveInspectionRoot(targetFormKey);
        DataGridView? dgv = null;
        if (!string.IsNullOrWhiteSpace(gridName))
            dgv = FindControlByName(root, gridName) as DataGridView;
        dgv ??= FindFirstControl<DataGridView>(root);

        if (dgv == null)
            throw new InvalidOperationException("Aucun tableau (DataGridView) trouvé sur la vue active.");

        var columns = dgv.Columns.Cast<DataGridViewColumn>().Select(c => string.IsNullOrWhiteSpace(c.HeaderText) ? c.Name : c.HeaderText).ToArray();
        var rows = new List<Dictionary<string, string>>();
        int max = Math.Clamp(limit, 1, 200);
        int taken = 0;

        foreach (DataGridViewRow row in dgv.Rows)
        {
            if (row.IsNewRow) continue;
            var dict = new Dictionary<string, string>();
            for (int c = 0; c < dgv.Columns.Count; c++)
            {
                var key = columns[c];
                if (dict.ContainsKey(key)) key = $"{key}_{c}";
                dict[key] = Convert.ToString(row.Cells[c].Value) ?? string.Empty;
            }
            rows.Add(dict);
            taken++;
            if (taken >= max) break;
        }

        return new
        {
            gridName = dgv.Name,
            columns,
            totalRows = dgv.Rows.Cast<DataGridViewRow>().Count(r => !r.IsNewRow),
            returnedRows = rows.Count,
            rows
        };
    });

    public (string Path, int Width, int Height, string Base64Png) CaptureScreenshot(string? targetFormKey = null) => OnUi(() =>
    {
        PruneClosedForms();
        Form targetForm = _mainForm;
        if (!string.IsNullOrWhiteSpace(targetFormKey) && _openForms.TryGetValue(targetFormKey, out var named) && !named.IsDisposed)
            targetForm = named;
        else if (_openForms.Count > 0)
            targetForm = _openForms.Values.Last();
        else if (FindActiveModalForm() is { } modal)
            targetForm = modal;

        targetForm.Refresh();
        Application.DoEvents();

        using var bmp = RenderFormBitmap(targetForm);
        var dir = Path.Combine(Path.GetTempPath(), "GStockSW4_MCP");
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"shot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png");
        bmp.Save(path, ImageFormat.Png);

        using var ms = new MemoryStream();
        bmp.Save(ms, ImageFormat.Png);
        var b64 = Convert.ToBase64String(ms.ToArray());

        return (path, bmp.Width, bmp.Height, b64);
    });

    public object RefreshActiveView() => OnUi(() =>
    {
        PruneClosedForms();
        var (targetName, root) = ResolveInspectionRoot(null);
        root.Visible = false;
        root.Visible = true;
        root.Refresh();
        Application.DoEvents();
        return new { refreshed = true, target = targetName };
    });

    public void ShutdownForTest() => RunOnUi(() => _mainForm.Close());

    private PageCatalogEntry? ResolvePage(string keyOrAlias)
    {
        var q = keyOrAlias.Trim();
        return PageCatalog.FirstOrDefault(p => string.Equals(p.PageKey, q, StringComparison.OrdinalIgnoreCase))
            ?? PageCatalog.FirstOrDefault(p => p.Aliases.Any(a => string.Equals(a, q, StringComparison.OrdinalIgnoreCase)))
            ?? PageCatalog.FirstOrDefault(p => p.Title.Contains(q, StringComparison.OrdinalIgnoreCase));
    }

    private (string TargetName, Control Root) ResolveInspectionRoot(string? targetFormKey)
    {
        PruneClosedForms();
        if (!string.IsNullOrWhiteSpace(targetFormKey))
        {
            if (!_openForms.TryGetValue(targetFormKey, out var form) || form.IsDisposed)
            {
                form = Application.OpenForms.Cast<Form>()
                    .LastOrDefault(f => !f.IsDisposed && f.Visible &&
                        string.Equals(f.GetType().Name, targetFormKey, StringComparison.OrdinalIgnoreCase));
                if (form == null)
                    throw new InvalidOperationException($"Formulaire '{targetFormKey}' non ouvert.");
            }
            return (targetFormKey, form);
        }

        if (_openForms.Count > 0)
        {
            var last = _openForms.Last();
            return (last.Key, last.Value);
        }

        var modal = FindActiveModalForm();
        if (modal != null)
            return (modal.GetType().Name, modal);

        return (_mainForm.CurrentPageKey, _mainForm.CurrentPageContent ?? _mainForm);
    }

    private Form? FindActiveModalForm()
    {
        for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
        {
            var f = Application.OpenForms[i];
            if (f != null && !f.IsDisposed && f.Visible && f != _mainForm)
                return f;
        }
        return null;
    }

    private void PruneClosedForms()
    {
        var dead = _openForms.Where(kv => kv.Value.IsDisposed || !kv.Value.Visible).Select(kv => kv.Key).ToList();
        foreach (var k in dead)
            _openForms.Remove(k);
    }

    private void BringMainForward()
    {
        if (MainForm.IsHeadlessTestMode) return;
        if (_mainForm.WindowState == FormWindowState.Minimized)
            _mainForm.WindowState = FormWindowState.Normal;
        _mainForm.Activate();
    }

    private static void CollectControls(Control parent, List<object> output, int maxControls)
    {
        foreach (Control c in parent.Controls)
        {
            if (output.Count >= maxControls) break;
            if (!c.Visible) continue;

            if (IsInspectableControl(c))
            {
                output.Add(DescribeControl(c));
            }

            if (c.HasChildren && c is not DataGridView)
                CollectControls(c, output, maxControls);
        }
    }

    private static bool IsInspectableControl(Control c) =>
        c is Button or GlowButton or TextBoxBase or LookupTextBox or ComboBox or LookupComboBox
            or CheckBox or RadioButton or ToggleSwitchControl or NumericUpDown
            or DateTimePicker or SmoothDatePicker or DataGridView
            || (c is Label lbl && !string.IsNullOrWhiteSpace(lbl.Text) && !string.IsNullOrWhiteSpace(lbl.Name));

    private static object DescribeControl(Control c)
    {
        string? val = c switch
        {
            CheckBox chk => chk.Checked.ToString(),
            RadioButton rb => rb.Checked.ToString(),
            ToggleSwitchControl sw => sw.Checked.ToString(),
            NumericUpDown num => num.Value.ToString(CultureInfo.InvariantCulture),
            DateTimePicker dtp => dtp.Value.ToString("yyyy-MM-dd"),
            _ => c.Text
        };

        int? rows = c is DataGridView dgv ? dgv.Rows.Count : null;
        return new
        {
            name = c.Name,
            type = c.GetType().Name,
            text = val ?? string.Empty,
            enabled = c.Enabled,
            rowCount = rows
        };
    }

    private static Control? FindControlByName(Control root, string name)
    {
        foreach (Control c in root.Controls)
        {
            if (string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase))
                return c;
            var child = FindControlByName(c, name);
            if (child != null) return child;
        }
        return null;
    }

    private static Control? FindControlByText(Control root, string text)
    {
        foreach (Control c in root.Controls)
        {
            if (c.Visible && (c is Button or GlowButton) &&
                string.Equals(c.Text?.Trim(), text.Trim(), StringComparison.OrdinalIgnoreCase))
                return c;
            var child = FindControlByText(c, text);
            if (child != null) return child;
        }
        return null;
    }

    private static T? FindFirstControl<T>(Control root) where T : Control
    {
        foreach (Control c in root.Controls)
        {
            if (c is T match && c.Visible) return match;
            var child = FindFirstControl<T>(c);
            if (child != null) return child;
        }
        return null;
    }

    private static bool ParseBool(string value)
    {
        var v = value.Trim();
        return v.Equals("true", StringComparison.OrdinalIgnoreCase) ||
               v.Equals("1", StringComparison.Ordinal) ||
               v.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
               v.Equals("oui", StringComparison.OrdinalIgnoreCase);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    private static Bitmap RenderFormBitmap(Form f)
    {
        int w = Math.Max(100, f.Width);
        int h = Math.Max(100, f.Height);
        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        var hdc = g.GetHdc();
        try
        {
            const uint pwRenderFullContent = 2;
            if (!PrintWindow(f.Handle, hdc, pwRenderFullContent))
            {
                g.ReleaseHdc(hdc);
                f.DrawToBitmap(bmp, new Rectangle(0, 0, w, h));
                return bmp;
            }
        }
        finally
        {
            try { g.ReleaseHdc(hdc); } catch { }
        }
        return bmp;
    }
}
