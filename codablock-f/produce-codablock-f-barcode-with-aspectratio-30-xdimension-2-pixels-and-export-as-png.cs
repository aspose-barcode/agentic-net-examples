// Title: Generate Codablock‑F barcode with custom aspect ratio and X‑dimension and save as PNG
// Description: This example creates a Codablock‑F barcode, sets its aspect ratio to 30 and X‑dimension to 2 pixels, then saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for the Codablock‑F symbology. It covers configuring barcode parameters such as XDimension and AspectRatio via the BarcodeGenerator and saving the result in a common image format. Developers working with high‑density 2‑D barcodes can use this pattern to customize size and export options.
// Prompt: Produce a Codablock‑F barcode with AspectRatio 30, XDimension 2 pixels, and export as PNG.
// Tags: codablock-f, barcode generation, aspectratio, xdimension, png, aspose.barcode, image export

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode with specific visual parameters
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Create a BarcodeGenerator for Codablock‑F with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, "Sample Text"))
        {
            // Set the X‑dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Adjust the aspect ratio of the Codablock‑F barcode to 30.
            generator.Parameters.Barcode.Codablock.AspectRatio = 30f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}