// Title: Generate Australia Post Barcode (FCC 11) with Custom Height and Save as PNG
// Description: This example creates an Australia Post barcode using the FCC 11 format, sets the bar height to 70 pixels, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Australia Post symbology. Shows how to configure barcode parameters such as bar height and X‑dimension using the BarcodeGenerator class, then export the result to a PNG image. Useful for developers needing to integrate postal barcode creation into .NET applications, covering typical use cases like shipping label generation and batch processing.
// Prompt: Generate an Australia Post barcode with FCC 11, set BarHeight.Pixels 70, and save PNG.
// Tags: australia post,barcode,generation,save png,barheight,x-dimension,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Australia Post barcode (FCC 11) with a custom bar height and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Creates the output directory, generates the barcode, and saves it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define and create the output folder relative to the current directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "AustraliaPostFCC11.png");

        // Initialize the barcode generator for Australia Post (FCC 11) with the sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "1101234567"))
        {
            // Set the bar height to 70 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 70f;

            // Optionally adjust the X-dimension (module width) to 4 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}