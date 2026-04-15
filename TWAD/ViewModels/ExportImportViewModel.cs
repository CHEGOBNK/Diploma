using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Services;
using CommunityToolkit.Maui.Storage;

namespace TWAD.ViewModels
{
    public partial class ExportImportViewModel : ObservableObject
    {
        private readonly AccountService _accounts;
        private readonly ExportService _export;

        [ObservableProperty] private string _statusText = string.Empty;
        [ObservableProperty] private bool _hasStatus = false;

        [ObservableProperty] private bool _isEncrypted = true;
        [ObservableProperty] private bool _isJsonExport = true;

        public ExportImportViewModel(AccountService accounts, ExportService export)
        {
            _accounts = accounts;
            _export = export;
        }

        [RelayCommand]
        private async Task ExportAsync()
        {
            var all = await _accounts.GetAllWithSecretsAsync();
            var content = _export.Export(all, IsJsonExport, IsEncrypted);

            using var stream = new MemoryStream(
                System.Text.Encoding.UTF8.GetBytes(content));

            string fileName = IsJsonExport ? "twad-backup.json" : "twad-backup.txt";
            if (IsEncrypted) fileName += ".twad";

            var result = await FileSaver.Default.SaveAsync(
                fileName, stream, CancellationToken.None);

            ShowStatus(result.IsSuccessful
                ? "Backup saved successfully."
                : "Export cancelled.");
        }

        [RelayCommand]
        private async Task ImportAsync()
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select TWAD backup",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.Android, ["application/json"] },
                { DevicePlatform.WinUI,   [".json"] }
            })
            });

            if (result is null) return;

            await using var stream = await result.OpenReadAsync();
            using var reader = new StreamReader(stream);
            string json = await reader.ReadToEndAsync();

            try
            {
                var accounts = _export.Import(json);
                foreach (var account in accounts)
                    await _accounts.AddAsync(account);

                ShowStatus($"Imported {accounts.Count} account(s).");
            }
            catch (Exception ex)
            {
                ShowStatus($"Import failed: {ex.Message}");
            }
        }

        [RelayCommand]
        private Task GoBackAsync() => Shell.Current.GoToAsync("..");

        private void ShowStatus(string message)
        {
            StatusText = message;
            HasStatus = true;
        }
    }
}
