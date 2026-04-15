using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Crypto;
using TWAD.Core.Models;

namespace TWAD.ViewModels
{
    public partial class AccountCodeViewModel : ObservableObject
    {
        private readonly AccountModel _account;

        public Guid Id => _account.Id;
        public string DisplayName => _account.DisplayName;
        public string Issuer => _account.Issuer;
        public string Label => _account.Label;

        [ObservableProperty] private string _code = "------";
        [ObservableProperty] private double _fractionLeft = 1.0;
        [ObservableProperty] private int _secondsLeft = 30;
        [ObservableProperty] private bool _isCopied = false;

        public string FormattedCode => Code.Length == 6
            ? $"{Code[..3]} {Code[3..]}"
            : Code;

        public AccountCodeViewModel(AccountModel account)
        {
            _account = account;
            Refresh();
        }

        public void Refresh()
        {
            Code = TotpGenerator.Generate(_account);
            FractionLeft = TimeStepCalculator.FractionRemaining(
                               DateTimeOffset.UtcNow, _account.Period);
            SecondsLeft = TimeStepCalculator.SecondsRemaining(
                               DateTimeOffset.UtcNow, _account.Period);
            OnPropertyChanged(nameof(FormattedCode));
        }

        public async Task CopyCodeAsync()
        {
            await Clipboard.Default.SetTextAsync(Code);
            IsCopied = true;
            await Task.Delay(2000);
            IsCopied = false;
        }
    }
}
