// Title: Generate PDF417 barcode with reader initialization flag and save as PNG
// Description: Demonstrates how to enable the hardware reader initialization flag for a PDF417 barcode, generate the barcode, and export it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating barcodes for scanning devices that require reader initialization, customizing barcode dimensions, and exporting images for downstream processing. Developers often need to adjust generation parameters such as XDimension and reader flags to meet specific hardware requirements.
// Prompt: Enable hardware reader initialization flag by setting IsReaderInitialization true, generate PDF417, and export PNG.
// Tags: pdf417, barcode generation, reader initialization, png, aspose.barcode, encode types, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a PDF417 barcode with the reader initialization flag enabled
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output folder and ensure it exists.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDirectory);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDirectory, "Pdf417ReaderInitialization.png");

        // Create a BarcodeGenerator for PDF417 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Aspose Barcode PDF417 Example"))
        {
            // Set the X dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Enable the hardware reader initialization flag.
            generator.Parameters.Barcode.Pdf417.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"PDF417 barcode with reader initialization flag saved to: {outputPath}");
    }
}