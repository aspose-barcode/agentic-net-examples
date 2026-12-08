// Title: Generate and Validate QR Code Barcode in a Console Application
// Description: Demonstrates how to generate a QR Code barcode using Aspose.BarCode, save it as PNG, and validate it with the built‑in reader.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them. Typical scenarios include unit‑test validation, automated document processing, and integration testing where developers need to ensure that generated barcodes are readable and contain the expected data.
// Prompt: Generate a QR Code barcode and integrate generation into unit test suite for validation.
// Tags: qr code, barcode generation, barcode recognition, unit test, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a QR Code barcode, saves it to a temporary file,
/// reads it back for validation, and cleans up resources.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that performs the generation, validation and cleanup.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder to store the generated barcode image.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeQR_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the text to encode and the full path for the output PNG file.
        string barcodeText = "Hello Aspose QR!";
        string imagePath = Path.Combine(tempFolder, "qr.png");

        // --------------------------------------------------------------------
        // Generate QR Code using BarcodeGenerator.
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, barcodeText))
        {
            // Set module size (pixel dimension) and error correction level.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the barcode as a PNG image.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Read and validate the generated QR Code using BarCodeReader.
        // --------------------------------------------------------------------
        BaseDecodeType decodeType = DecodeType.QR;
        bool validationSuccess = false;

        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            var results = reader.ReadBarCodes();
            validationSuccess = results != null && results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText);
        }

        // Output validation result.
        Console.WriteLine(validationSuccess ? "QR Code validation succeeded." : "QR Code validation failed.");

        // --------------------------------------------------------------------
        // Clean up temporary files and folder.
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            if (Directory.Exists(tempFolder))
                Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit.
        }
    }
}