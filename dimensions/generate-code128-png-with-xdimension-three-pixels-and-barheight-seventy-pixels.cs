// Title: Generate Code128 barcode PNG with custom dimensions
// Description: Demonstrates creating a Code128 barcode image with a 3‑pixel X‑dimension and a 70‑pixel bar height, saved as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode visual parameters such as XDimension and BarHeight using the BarcodeGenerator class. Typical use cases include producing high‑resolution barcodes for printing or embedding in documents. Developers often need to adjust these settings to meet scanner specifications or design requirements.
// Prompt: Generate a Code128 PNG with XDimension three pixels and BarHeight seventy pixels.
// Tags: code128, barcode, generation, png, xdimension, barheight, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PNG with specific dimensions using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures dimensions, saves the image, and outputs the file path.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "Code128.png");

        // Initialize the barcode generator with Code128 symbology and the data string "ASPOSE"
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Set the X-dimension (module width) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Set the bar height to 70 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 70f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}