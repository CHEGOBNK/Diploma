using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Models;
using TWAD.Core.Parsing;
using TWAD.Core.Services;
using TWAD.Services;

namespace TWAD.ViewModels
{
    [QueryProperty(nameof(Mode), "mode")]
    public partial class AddAccountViewModel : ObservableObject
    {
        private readonly AccountService _accounts;
        private readonly QrScannerService _scanner;

        [ObservableProperty] private string _issuer = string.Empty;
        [ObservableProperty] private string _label = string.Empty;
        [ObservableProperty] private string _secret = string.Empty;
        [ObservableProperty] private string _uriText = string.Empty;
        [ObservableProperty] private string _errorText = string.Empty;
        [ObservableProperty] private bool _hasError = false;
        
        [ObservableProperty] private bool _isManual = false;
        [ObservableProperty] private bool _isScanning = true;
        [ObservableProperty] private bool _isUriEntry = false;

        private string _mode = string.Empty;
        public string Mode
        {
            get => _mode;
            set
            {
                _mode = value;
                ApplyMode(value);
            }
        }

        [RelayCommand]
        private async Task ChangeMode(string mode)
        {
            HasError = false;
            if (mode == "cancel")
            {
                await Shell.Current.GoToAsync("..");
                return;
            }
            ApplyMode(mode);
        }

        private void ApplyMode(string mode)
        {
            _mode = mode; 
            IsScanning = mode == "scan";
            IsManual = mode == "manual";
            IsUriEntry = mode == "uri";
        }

        public AddAccountViewModel(AccountService accounts, QrScannerService scanner)
        {
            _accounts = accounts;
            _scanner = scanner;
        }

        [RelayCommand]
        private async Task SaveUriAsync()
        {
            if (string.IsNullOrWhiteSpace(UriText)) return;
            await TryAddFromUriAsync(UriText);
        }

        public async Task HandleScannedUriAsync(string uri)
        {
            if (!await TryAddFromUriAsync(uri))
                ShowError("Could not read QR code. Try entering manually.");
        }

        [RelayCommand]
        private async Task ScanFromImageAsync()
        {
            try
            {
                string? uri = await _scanner.ScanFromImageAsync();
                if (uri is null) return;
                await TryAddFromUriAsync(uri);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        [RelayCommand]
        private async Task SaveManualAsync()
        {
            HasError = false;

            if (string.IsNullOrWhiteSpace(Label))
            { ShowError("Account name is required."); return; }

            if (!SecretValidator.IsValid(Secret))
            { ShowError("Secret key is not valid Base32."); return; }

            var account = new AccountModel
            {
                Issuer = Issuer.Trim(),
                Label = Label.Trim(),
                Secret = SecretValidator.Normalise(Secret)
            };

            await _accounts.AddAsync(account);
            await Shell.Current.GoToAsync("..");
        }

        private async Task<bool> TryAddFromUriAsync(string uri)
        {
            try
            {
                var account = OtpAuthUriParser.Parse(uri);
                await _accounts.AddAsync(account);
                await Shell.Current.GoToAsync("..");
                return true;
            }
            catch (FormatException ex)
            {
                ShowError(ex.Message);
                return false;
            }
        }

        private void ShowError(string message)
        {
            ErrorText = message;
            HasError = true;
        }
    }
}