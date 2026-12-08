// Title: Generate high‑resolution Code128 barcode image for glossy label printing
// Description: Demonstrates how to create a Code128 barcode at 600 DPI using Aspose.BarCode, suitable for high‑quality glossy label applications.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include producing high‑resolution barcodes for printing on glossy labels, packaging, or product identification where clarity and detail are critical. Developers often need to adjust resolution, module size, and output format to meet printing specifications.
// Prompt: Generate a barcode image at 600 DPI resolution for high‑quality glossy label printing.
// Tags: code128, highresolution, png, barcodelibrary, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a high‑resolution Code128 barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates a temporary folder, generates a 600 DPI Code128 barcode, and saves it as PNG.
    /// </summary>
    static void Main()
    {
        // Prepare a unique temporary output folder
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Define the full path for the resulting PNG file
        string outputPath = Path.Combine(outputFolder, "HighResBarcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired data
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the image resolution to 600 DPI for glossy label printing
            generator.Parameters.Resolution = 600f;

            // Optionally adjust the module (X) dimension for better scaling on high‑resolution output
            generator.Parameters.Barcode.XDimension.Millimeters = 0.5f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine("Barcode image saved to: " + outputPath);
    }
}