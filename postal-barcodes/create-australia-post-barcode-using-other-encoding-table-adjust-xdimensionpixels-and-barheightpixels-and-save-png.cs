// Title: Generate Australia Post barcode with custom encoding and dimensions
// Description: Demonstrates how to create an Australia Post barcode, set the encoding table to "Other", adjust X‑dimension and bar height, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameter settings. Developers often need to customize barcode appearance (size, encoding) for postal services, retail, or logistics applications. The snippet shows typical steps: initializing the generator, configuring parameters, and exporting to an image format.
// Prompt: Create an Australia Post barcode using Other encoding table, adjust XDimension.Pixels and BarHeight.Pixels, and save PNG.
// Tags: australia post, barcode, generation, encoding, dimensions, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generation of an Australia Post barcode with custom encoding and dimensions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, configures parameters, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define and create the output folder where the PNG will be stored
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Australia Post barcode data (FCC 62, 8‑digit sorting code, no customer info)
        string codeText = "6201234567";

        // Initialize the barcode generator with the Australia Post symbology and the data string
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set the X‑dimension (module width) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Set the bar height to 50 pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Use the "Other" encoding table for Australian Post barcodes
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.Other;

            // Build the full file path for the output PNG image
            string outputPath = Path.Combine(outputDir, "AustraliaPostOther.png");

            // Save the generated barcode as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Inform the user where the file was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
    }
}