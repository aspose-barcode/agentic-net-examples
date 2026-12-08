// Title: Generate high‑resolution barcode image with custom DPI
// Description: Demonstrates creating a Code128 barcode and saving it as a PNG with a specified DPI for high‑resolution printing.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes suitable for label printing, packaging, and inventory systems. Developers often need to control image resolution for crisp printing on various media; this snippet illustrates setting the DPI and other parameters before saving the image.
// Prompt: Implement method to generate barcode with custom DPI setting for high‑resolution printing requirements.
// Tags: barcode symbology, generation, png, high resolution, dpi, aspose.barcode, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an entry point that generates a Code128 barcode image with a custom DPI setting.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a temporary directory, generates a barcode, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder to store the generated barcode image.
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(tempDir);

        // Build the full file path for the PNG output.
        string outputPath = Path.Combine(tempDir, "barcode.png");

        // Text to encode in the barcode.
        string codeText = "ASPOSE";

        // Desired image resolution in dots per inch.
        float resolutionDpi = 300f;

        // Generate the barcode with the specified parameters.
        GenerateBarcode(codeText, outputPath, resolutionDpi);

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a barcode image using the specified text, output path, and DPI resolution.
    /// </summary>
    /// <param name="codeText">The data to encode in the barcode.</param>
    /// <param name="outputPath">The file system path where the image will be saved.</param>
    /// <param name="resolutionDpi">The image resolution in dots per inch.</param>
    static void GenerateBarcode(string codeText, string outputPath, float resolutionDpi)
    {
        // Initialize the barcode generator with Code128 symbology and the provided text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the image resolution (DPI) for high‑quality output.
            generator.Parameters.Resolution = resolutionDpi;

            // Define the X-dimension (module width) in millimeters.
            generator.Parameters.Barcode.XDimension.Millimeters = 1f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }
    }
}