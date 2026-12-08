// Title: Generate Australia Post Barcode and Save as PNG
// Description: Demonstrates creating an Australia Post barcode with specific dimensions and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.AustraliaPost. Typical use cases include creating shipping labels, tracking numbers, or any Australia Post compliant barcodes. Developers often need to customize size parameters such as XDimension and BarHeight before exporting the barcode to common image formats like PNG.
// Prompt: Generate an Australia Post barcode with XDimension.Pixels 4, BarHeight.Pixels 200, and save PNG.
// Tags: barcode, australia post, generation, png, aspose.barcode, xdimension, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Australia Post barcode with custom dimensions
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory for the generated barcode image
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            // Create the directory if it does not already exist
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the PNG file to be saved
        string outputPath = Path.Combine(outputDir, "AustraliaPost.png");

        // Initialize the barcode generator with Australia Post symbology and sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "1101234567"))
        {
            // Set the X-dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            // Set the bar height to 200 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 200;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Australia Post barcode saved to: {outputPath}");
    }
}