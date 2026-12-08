// Title: Barcode decoding with StripFNC fallback
// Description: This example generates a Code128 barcode image, then attempts to decode it first with StripFNC disabled and retries with StripFNC enabled if the first attempt fails.
// Category-Description: Demonstrates Aspose.BarCode decoding techniques, focusing on the BarCodeReader and BarcodeSettings classes. Typical scenarios include handling barcodes that contain Function Code (FNC) characters where stripping may be required. Developers often need to toggle StripFNC to improve recognition reliability across varied barcode data.
// Prompt: Implement a fallback mechanism that retries decoding with StripFNC true if initial attempt with false fails.
// Tags: code128, barcode, decoding, stripfnc, fallback, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a Code128 barcode and decoding it with a fallback
/// mechanism that toggles the StripFNC setting.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode image and invokes the fallback decoder.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder and file path for the barcode image
        string tempFolder = Path.Combine(Path.GetTempPath(), "FallbackDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "code128.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "Aspose123"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Decode the generated barcode using the fallback mechanism
        DecodeWithFallback(barcodePath);
    }

    /// <summary>
    /// Attempts to decode a barcode image first with StripFNC disabled, then
    /// retries with StripFNC enabled if the initial attempt yields no results.
    /// </summary>
    /// <param name="imagePath">Full path to the barcode image file.</param>
    static void DecodeWithFallback(string imagePath)
    {
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Define the decode type for Code128 barcodes
        BaseDecodeType decodeType = DecodeType.Code128;

        // First attempt: StripFNC = false
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            reader.BarcodeSettings.StripFNC = false;
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results != null && results.Length > 0)
            {
                Console.WriteLine("Decoding succeeded with StripFNC = false:");
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                }
                return; // Successful decode; no need for fallback
            }
        }

        // Fallback attempt: StripFNC = true
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            reader.BarcodeSettings.StripFNC = true;
            BarCodeResult[] results = reader.ReadBarCodes();

            if (results != null && results.Length > 0)
            {
                Console.WriteLine("Decoding succeeded with StripFNC = true (fallback):");
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                }
            }
            else
            {
                Console.WriteLine("Decoding failed with both StripFNC settings.");
            }
        }
    }
}