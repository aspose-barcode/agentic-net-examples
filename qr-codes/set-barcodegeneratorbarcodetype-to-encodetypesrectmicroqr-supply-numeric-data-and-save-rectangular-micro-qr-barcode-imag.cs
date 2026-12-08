// Title: Generate a Rectangular Micro QR barcode image
// Description: Demonstrates creating a rectangular Micro QR (RectMicroQR) barcode with numeric data and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.RectMicroQR. Developers commonly generate QR codes for product tracking, inventory, or mobile app interactions, and need to customize dimensions and output formats. The snippet shows setting X‑dimension, specifying data, and saving the image, a typical workflow for barcode creation tasks.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.RectMicroQR, supply numeric data, and save the rectangular Micro QR barcode image.
// Tags: barcode, rectmicroqr, qr, generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a rectangular Micro QR barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates output folder, generates the barcode, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "RectMicroQRDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outPath = Path.Combine(outputDir, "RectMicroQR.png");

        // Initialize the barcode generator with RectMicroQR type and numeric data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.RectMicroQR, "1234567890"))
        {
            // Explicitly set the barcode type (redundant but clarifies intent)
            generator.BarcodeType = EncodeTypes.RectMicroQR;

            // Adjust the X dimension (module size) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Rectangular Micro QR barcode saved to: {outPath}");
    }
}