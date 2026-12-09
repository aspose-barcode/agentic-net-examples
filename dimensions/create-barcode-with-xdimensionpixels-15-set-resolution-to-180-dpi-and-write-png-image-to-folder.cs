// Title: Generate Code128 barcode with custom XDimension and resolution, save as PNG
// Description: This example creates a Code128 barcode, sets the X-dimension to 15 pixels, configures the image resolution to 180 dpi, and writes the result as a PNG file to a temporary folder.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting barcode parameters such as XDimension and image resolution, and saving the output in PNG format. Developers creating barcodes for product labels, inventory systems, or shipping documents often need to control size and quality; this example shows the typical API usage for those scenarios.
// Prompt: Create barcode with XDimension.Pixels 15, set resolution to 180 dpi, and write PNG image to folder.
// Tags: code128, xdimension, resolution, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code128 barcode with a specific X-dimension and resolution,
/// then save it as a PNG image to a temporary directory.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Define the output folder inside the system's temporary directory and ensure it exists.
        string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeExample");
        Directory.CreateDirectory(outputFolder);

        // Build the full path for the PNG file to be saved.
        string outputPath = Path.Combine(outputFolder, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X-dimension (module width) to 15 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 15f;

            // Configure the image resolution to 180 dots per inch.
            generator.Parameters.Resolution = 180f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}