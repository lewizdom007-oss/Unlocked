using DarsUnlocker.Models;
using DarsUnlocker.Services;

namespace DarsUnlocker;

public sealed class MainForm : Form
{
    private readonly SettingsService _settings = new();
    private readonly BindingSource _binding = new();
    private readonly DataGridView _grid = new();
    private readonly TextBox _log = new();
    private List<ToolEntry> _tools = [];

    public MainForm()
    {
        Text = "DarsUnlocker — Clean Launcher";
        Width = 980;
        Height = 650;
        MinimumSize = new Size(760, 480);
        StartPosition = FormStartPosition.CenterScreen;

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        Controls.Add(root);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        AddButton(buttons, "Tambah", AddTool);
        AddButton(buttons, "Pilih EXE", BrowseExecutable);
        AddButton(buttons, "Jalankan", LaunchSelected);
        AddButton(buttons, "ADB devices", async () => await ShowAdbDevicesAsync());
        AddButton(buttons, "Hapus", RemoveSelected);
        AddButton(buttons, "Simpan", SaveSettings);
        root.Controls.Add(buttons, 0, 0);

        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AllowUserToAddRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.RowHeadersVisible = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nama tool", DataPropertyName = nameof(ToolEntry.DisplayName), FillWeight = 22 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Path executable", DataPropertyName = nameof(ToolEntry.ExecutablePath), FillWeight = 48 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Argumen", DataPropertyName = nameof(ToolEntry.Arguments), FillWeight = 30 });
        root.Controls.Add(_grid, 0, 1);

        _log.Dock = DockStyle.Fill;
        _log.Multiline = true;
        _log.ReadOnly = true;
        _log.ScrollBars = ScrollBars.Vertical;
        root.Controls.Add(_log, 0, 2);

        _tools = _settings.Load();
        _binding.DataSource = _tools;
        _grid.DataSource = _binding;
        Log("Launcher siap. Atur path executable tool lokal, lalu klik Jalankan.");
        Log("Konfigurasi disimpan lokal di %LOCALAPPDATA%\\DarsUnlocker\\tools.json.");
    }

    private static void AddButton(FlowLayoutPanel panel, string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, Padding = new Padding(8, 4, 8, 4), Margin = new Padding(3, 3, 8, 3) };
        button.Click += (_, _) => action();
        panel.Controls.Add(button);
    }

    private ToolEntry? SelectedTool => _grid.CurrentRow?.DataBoundItem as ToolEntry;

    private void AddTool()
    {
        _tools.Add(new ToolEntry { DisplayName = "Tool baru" });
        _binding.ResetBindings(false);
        _grid.CurrentCell = _grid.Rows[^1].Cells[0];
    }

    private void BrowseExecutable()
    {
        var tool = SelectedTool;
        if (tool is null) { Log("Pilih baris tool terlebih dahulu."); return; }
        using var dialog = new OpenFileDialog
        {
            Title = "Pilih executable tool",
            Filter = "Executable (*.exe)|*.exe|All files (*.*)|*.*",
            CheckFileExists = true
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            tool.ExecutablePath = dialog.FileName;
            _binding.ResetBindings(false);
            Log($"Path diperbarui: {tool.DisplayName}");
        }
    }

    private void LaunchSelected()
    {
        var tool = SelectedTool;
        if (tool is null) { Log("Pilih tool yang ingin dijalankan."); return; }
        try
        {
            var process = ProcessLauncher.Start(tool);
            Log(process is null ? $"Tidak dapat memulai {tool.DisplayName}." : $"Menjalankan {tool.DisplayName} (PID {process.Id}).");
        }
        catch (Exception ex) { Log($"Gagal menjalankan {tool.DisplayName}: {ex.Message}"); }
    }

    private async Task ShowAdbDevicesAsync()
    {
        var adb = _tools.FirstOrDefault(x => x.DisplayName.Contains("ADB", StringComparison.OrdinalIgnoreCase));
        try
        {
            Log(await AdbDiagnostics.GetDevicesAsync(adb?.ExecutablePath ?? "adb.exe"));
        }
        catch (Exception ex) { Log($"ADB diagnostics gagal: {ex.Message}"); }
    }

    private void RemoveSelected()
    {
        var tool = SelectedTool;
        if (tool is null) return;
        _tools.Remove(tool);
        _binding.ResetBindings(false);
        Log($"Dihapus dari daftar: {tool.DisplayName}");
    }

    private void SaveSettings()
    {
        try
        {
            _grid.EndEdit();
            _settings.Save(_tools);
            Log("Konfigurasi berhasil disimpan.");
        }
        catch (Exception ex) { Log($"Gagal menyimpan konfigurasi: {ex.Message}"); }
    }

    private void Log(string message)
    {
        _log.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        try { _grid.EndEdit(); _settings.Save(_tools); }
        catch { /* Keep shutdown available if local settings cannot be written. */ }
        base.OnFormClosing(e);
    }
}
