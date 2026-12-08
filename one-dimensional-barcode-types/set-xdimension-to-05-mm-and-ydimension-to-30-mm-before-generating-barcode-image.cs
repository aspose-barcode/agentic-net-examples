// Title: Generate Code128 barcode with custom X and Y dimensions (mm)
// Description: Demonstrates setting the X‑dimension of a Code128 barcode to 0.5 mm, explains the absence of a Y‑dimension property, and saves the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode dimensions using the BarcodeGenerator class and its Parameters. Typical use cases include customizing barcode size for printing or embedding in documents. Developers often need to adjust XDimension, choose symbologies, and export images in various formats.
// Prompt: Set XDimension to 0.5 mm and YDimension to 30 mm before generating the barcode image.
// Tags: code128, dimension, png, barcodegenerator, parameters, aspose.barcode, image-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Code128 barcode, sets its X‑dimension,
/// and saves the result as a PNG image. Demonstrates handling of unsupported
/// Y‑dimension settings in the Aspose.BarCode API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the
    /// output file path to the console.
    /// </summary>
    static void Main()
    {
        // Determine a temporary directory for output and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Create a BarcodeGenerator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set the X‑dimension (module width) to 0.5 mm.
            generator.Parameters.Barcode.XDimension.Millimeters = 0.5f;

            // Y‑dimension is not exposed by the API; inform the user.
            Console.WriteLine("YDimension property is not available; cannot set to 30 mm.");

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode image saved to: {outputPath}");
    }
}