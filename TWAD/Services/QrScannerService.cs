using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Models;
using TWAD.Core.Parsing;
using ZXing;
using ZXingMaui = ZXing.Net.Maui;
using SkiaSharp;

namespace TWAD.Services
{
    public class QrScannerService
    {
        public async Task<string?> ScanFromImageAsync()
        {
            var options = new PickOptions
            {
                PickerTitle = "Select QR code image",
                FileTypes = FilePickerFileType.Images
            };

            var file = await FilePicker.Default.PickAsync(options);
            if (file is null) return null;

            await using var stream = await file.OpenReadAsync();

            using var bitmap = SKBitmap.Decode(stream);
            if (bitmap is null) return null;

            var reader = new BarcodeReaderGeneric();
            reader.Options.PossibleFormats = [BarcodeFormat.QR_CODE];
            reader.Options.TryHarder = true;

            var result = reader.Decode(
                bitmap.Bytes,
                bitmap.Width,
                bitmap.Height,
                RGBLuminanceSource.BitmapFormat.RGBA32);

            if (result is null)
                throw new System.FormatException("No QR code detected in the selected image.");

            return result.Text;
        }

        public static ZXingMaui.BarcodeReaderOptions CameraOptions => new()
        {
            Formats = ZXingMaui.BarcodeFormats.TwoDimensional,
            AutoRotate = true,
            Multiple = false
        };
    }
}
