// Title: Generate Code 16K Barcode and Save as PNG
// Description: This example creates a Code 16K barcode with the data "1234567890", configures the module size, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It covers setting symbology via EncodeTypes, adjusting barcode parameters such as XDimension, and exporting to common image formats like PNG. Developers frequently use these APIs to embed machine‑readable codes in documents, labels, or web pages, requiring precise control over size and format.
// Prompt: Instantiate BarcodeGenerator with EncodeTypes.Code16K and payload "1234567890", set XDimension.Pixels to 2, then save PNG.
// Tags: code16k, barcode, generation, png, aspose.barcode, encode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Code 16K barcode and save it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures its dimensions, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Determine a temporary file path for the output PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "code16k.png");

        // Create a BarcodeGenerator for Code 16K symbology with the specified data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "1234567890"))
        {
            // Set the X-dimension (module width) to 2 pixels for finer resolution.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}