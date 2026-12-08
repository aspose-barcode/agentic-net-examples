// Title: Generate QR Code with Retry Logic for File Save
// Description: Demonstrates creating a QR Code barcode using Aspose.BarCode and saving it to a PNG file with retry handling for transient I/O errors.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce QR Code images. Typical scenarios include generating QR codes for URLs, contact information, or product data, where developers often need robust file‑system handling to cope with temporary access issues.
// Prompt: Generate QR Code barcode and implement retry logic for transient file system errors during save.
// Tags: qr, barcode, generation, retry, io, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR Code barcode and saves it with retry logic for transient file system errors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR Code and attempts to save it, retrying on I/O failures.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the text to encode in the QR code.
        string qrText = "Sample QR Code generated with Aspose.BarCode";

        // Create a unique temporary folder for the output file.
        string outputFolder = Path.Combine(Path.GetTempPath(), "QrDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        string outputPath = Path.Combine(outputFolder, "qr.png");

        // Maximum number of attempts to save the file in case of transient I/O errors.
        const int maxAttempts = 3;

        // Initialize the barcode generator for QR encoding.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // Optional: set the QR error correction level to Medium.
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Attempt to save the QR code image, retrying on failure.
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"QR code saved successfully to: {outputPath} (attempt {attempt})");
                    break; // Exit loop on successful save.
                }
                catch (IOException ioEx)
                {
                    Console.WriteLine($"Attempt {attempt} failed with I/O error: {ioEx.Message}");
                    if (attempt == maxAttempts)
                    {
                        Console.WriteLine("All retry attempts exhausted. Unable to save the QR code.");
                    }
                }
            }
        }
    }
}