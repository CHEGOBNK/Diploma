using TWAD.ViewModels;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;

namespace TWAD.Pages;

public partial class AddAccountPage : ContentPage
{
    private readonly AddAccountViewModel _vm;
    private CameraBarcodeReaderView? _cameraView;

    public AddAccountPage(AddAccountViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        _vm.PropertyChanged += OnViewModelPropertyChanged;
    }

    private void OnViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AddAccountViewModel.IsScanning))
        {
            if (_vm.IsScanning)
                StartCamera();
            else
                StopCamera();
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_vm.IsScanning)
            StartCamera();
    }

    private async void StartCamera()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
        }

        if (status == PermissionStatus.Granted && _vm.IsScanning)
        {
            if (_cameraView == null)
            {
                _cameraView = new CameraBarcodeReaderView
                {
                    Options = Services.QrScannerService.CameraOptions,
                    IsDetecting = true
                };
                _cameraView.BarcodesDetected += OnBarcodesDetected;
            }
            CameraContainer.Content = _cameraView;
            _cameraView.IsDetecting = true;
        }
    }

    private void StopCamera()
    {
        if (_cameraView != null)
        {
            _cameraView.IsDetecting = false;
            CameraContainer.Content = null;
        }
    }

    private void OnBarcodesDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        var first = e.Results.FirstOrDefault();
        if (first is null) return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            _vm.IsScanning = false; 
            await _vm.HandleScannedUriAsync(first.Value);
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        StopCamera();
    }
}