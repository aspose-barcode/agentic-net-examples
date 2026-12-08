// Title: Generate Code16K barcode and export as PNG
// Description: Creates a Code16K barcode with payload "987654321", configures X-dimension and aspect ratio, and saves it as a PNG image.
// Category-Description: This example demonstrates Aspose.BarCode's barcode generation capabilities using the BarcodeGenerator class with EncodeTypes.Code16K. It shows how to adjust visual parameters such as XDimension and AspectRatio, then export the result to a PNG file. Developers working with barcode creation, customization, and image output will find this pattern useful for integrating barcode generation into .NET applications.
// Prompt: Generate a Code16K barcode with payload "987654321", set XDimension.Pixels to 1, AspectRatio to 10, then export PNG.
// Tags: code16k, barcode, generation, png, aspose.barcode, xdimension, aspectratio

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code16K barcode, customizing its dimensions, and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, applies settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "Code16K.png";

        // Initialize the barcode generator with the desired symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code16K, "987654321"))
        {
            // Set the X-dimension (module width) to 1 pixel.
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Adjust the aspect ratio specific to Code16K to 10.
            generator.Parameters.Barcode.Code16K.AspectRatio = 10f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}