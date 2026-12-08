// Title: Generate Swiss Post Additional Service Barcode (Codes 0327 & 0328) as PNG
// Description: This example creates a Swiss Post Additional Service barcode that encodes the service codes 0327 and 0328, and saves it as a PNG image file.
// Category-Description: Demonstrates Aspose.BarCode generation of Swiss Post parcel barcodes, focusing on the Additional Service variant. It uses BarcodeGenerator with EncodeTypes.SwissPostParcel, configures dimensions, and outputs PNG. Developers working with postal barcode standards often need to embed service codes for customs or handling instructions, and this snippet shows the typical API usage for such scenarios.
// Prompt: Produce a Swiss Post Additional Service barcode containing codes 0327 and 0328 and write PNG output.
// Tags: barcode, swisspost, additionalservice, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Swiss Post Additional Service barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures its appearance, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostAdditionalService_0327_0328.png");

        // Ensure the target directory exists
        string dir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        // Create a Swiss Post Additional Service barcode containing both codes 0327 and 0328
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "03270328"))
        {
            // Set barcode visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2f;          // Width of a single module
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;        // Height of the barcode bars
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None; // Hide human‑readable text

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}