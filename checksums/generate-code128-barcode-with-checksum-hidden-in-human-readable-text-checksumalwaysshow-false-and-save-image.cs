// Title: Generate Code128 barcode with hidden checksum in human‑readable text
// Description: Demonstrates creating a Code128 barcode where the checksum is not displayed in the human‑readable text and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as ChecksumAlwaysShow. It uses the BarcodeGenerator class with EncodeTypes.Code128 to produce barcodes for inventory, shipping, or labeling scenarios where the checksum should remain invisible to end users. Developers often need to customize human‑readable text visibility while generating images in various formats.
// Prompt: Generate a Code128 barcode with checksum hidden in human‑readable text (ChecksumAlwaysShow = false) and save the image.
// Tags: code128, checksum, barcode generation, png, aspose.barcode, human‑readable text

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with hidden checksum and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures checksum visibility, and writes the image to a temporary folder.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define output directory in the system's temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        // Ensure the directory exists
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the PNG image
        string filePath = Path.Combine(outputDir, "code128.png");

        // Initialize the barcode generator with Code128 symbology and the data to encode
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            // Hide the checksum in the human‑readable text
            generator.Parameters.Barcode.ChecksumAlwaysShow = false;
            // Save the generated barcode as a PNG image
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {filePath}");
    }
}