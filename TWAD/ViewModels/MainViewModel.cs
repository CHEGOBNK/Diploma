using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using TWAD.Core.Services;
using TWAD.Pages;
using TWAD.Services;

namespace TWAD.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly AccountService _accounts;
        private readonly TimerService _timer;
        private readonly QrScannerService _scanner;

        public ObservableCollection<AccountCodeViewModel> Items { get; } = [];

        [ObservableProperty] private bool _isEmpty = true;
        [ObservableProperty] private bool _isLoading = false;

        public MainViewModel(AccountService accounts, TimerService timer, QrScannerService scanner)
        {
            _accounts = accounts;
            _timer = timer;
            _scanner = scanner;
            _timer.SecondTick += OnSecondTick;
        }

        public async Task LoadAsync()
        {
            IsLoading = true;
            var all = await _accounts.GetAllWithSecretsAsync();
            Items.Clear();
            foreach (var a in all)
                Items.Add(new AccountCodeViewModel(a));
            IsEmpty = Items.Count == 0;
            IsLoading = false;
            _timer.Start();
        }

        private void OnSecondTick()
        {
            foreach (var item in Items)
                item.Refresh();
        }

        [RelayCommand]
        private async Task GoToAddAccountAsync()
        {
            string action = await Shell.Current.DisplayActionSheet(
                "Add Account", "Cancel", null,
                "Scan QR Code", "Import from Image", "Enter Manually", "Paste URI");

            switch (action)
            {
                case "Scan QR Code":
                    var status = await Permissions.RequestAsync<Permissions.Camera>();
                    if (status == PermissionStatus.Granted)
                        await Shell.Current.GoToAsync($"{nameof(AddAccountPage)}?mode=scan");
                    break;

                case "Import from Image":
                    await HandleImportFromImageAsync();
                    break;

                case "Enter Manually":
                    await Shell.Current.GoToAsync($"{nameof(AddAccountPage)}?mode=manual");
                    break;

                case "Paste URI":
                    await Shell.Current.GoToAsync($"{nameof(AddAccountPage)}?mode=uri");
                    break;
            }
        }

        private async Task HandleImportFromImageAsync()
        {
            try
            {
                string? uri = await _scanner.ScanFromImageAsync();
                if (string.IsNullOrEmpty(uri)) return;

                var account = TWAD.Core.Parsing.OtpAuthUriParser.Parse(uri);
                await _accounts.AddAsync(account);
                await LoadAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private Task GoToExportImportAsync() =>
            Shell.Current.GoToAsync(nameof(ExportImportPage));

        [RelayCommand]
        private async Task DeleteAccountAsync(AccountCodeViewModel item)
        {
            bool confirmed = await Shell.Current.DisplayAlert(
                "Remove account",
                $"Have you already removed TWAD from \"{item.DisplayName}\" in that service?\n\n" +
                "Deleting here first may lock you out.",
                "Yes, remove it",
                "Cancel");

            if (!confirmed) return;

            await _accounts.RemoveAsync(item.Id);
            Items.Remove(item);
            IsEmpty = Items.Count == 0;
        }

        [RelayCommand]
        private static Task CopyCodeAsync(AccountCodeViewModel item) =>
            item.CopyCodeAsync();
    }
}