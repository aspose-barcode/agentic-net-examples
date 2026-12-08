// Title: Generate Code128 barcode PNG with no human‑readable text
// Description: This example creates a Code128 barcode image in PNG format using Aspose.BarCode, setting the human‑readable text location to none.
// Category-Description: Demonstrates basic barcode generation with Aspose.BarCode. It shows how to configure barcode parameters such as X‑dimension and CodeText location, then save the result as a PNG file. Developers working with barcode creation, image export, or customizing barcode appearance will find this pattern useful for quick generation tasks.
// Prompt: Generate a Code128 PNG from supplied payload data with CodeLocation.None.
// Tags: code128, barcode, generation, png, aspose.barcode, codetextlocation, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode PNG with no human‑readable text using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode from command‑line argument or default payload and saves it as PNG.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is used as barcode payload.</param>
    static void Main(string[] args)
    {
        // Determine the payload: use first argument if provided, otherwise default to "1234567890"
        string payload = args.Length > 0 ? args[0] : "1234567890";

        // Build the full path for the output PNG file in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.png");

        // Initialize the barcode generator with Code128 symbology and the payload
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Set the X dimension (pixel width of the narrowest bar) to 2 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Hide the human‑readable text by setting its location to None
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}