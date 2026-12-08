// Title: Create Code128 barcode with custom XDimension and save as PNG
// Description: Demonstrates generating a Code128 barcode, setting the X‑dimension to 4 points, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension using the BarcodeGenerator class. Typical use cases include creating high‑quality barcodes for labeling, inventory, or shipping applications where precise module sizing is required. Developers often need to adjust XDimension to control barcode size and readability before exporting to common image formats.
// Prompt: Create a Code128 barcode, set XDimension 4, save PNG.
// Tags: code128, barcode, generation, xdimension, png, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a Code128 barcode, customizes its XDimension, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its size, and writes the file to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file name.
        string outputPath = "code128.png";

        // Initialize the barcode generator with Code128 symbology and the desired data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Set the XDimension (module width) to 4 points.
            generator.Parameters.Barcode.XDimension.Point = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}