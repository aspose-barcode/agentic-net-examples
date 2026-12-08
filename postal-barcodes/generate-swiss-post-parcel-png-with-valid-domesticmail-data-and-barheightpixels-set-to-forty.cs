// Title: Generate Swiss Post Parcel barcode PNG with custom bar height
// Description: Demonstrates creating a Swiss Post Parcel barcode image using Aspose.BarCode, setting a specific bar height, and saving as PNG.
// Category-Description: This example belongs to the barcode generation category of Aspose.BarCode. It showcases the BarcodeGenerator class with EncodeTypes.SwissPostParcel, configuring barcode parameters such as BarHeight and XDimension, and exporting the result to an image file. Developers working on shipping, logistics, or document automation often need to generate printable barcode images for postal services.
// Prompt: Generate a Swiss Post Parcel PNG with valid domestic-mail data and BarHeight.Pixels set to forty.
// Tags: swisspost, parcel, barcode, generation, png, barheight, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Swiss Post Parcel barcode PNG with a custom bar height.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and saves it to a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "SwissPostDomesticMail.png");

        // Initialize the barcode generator with Swiss Post Parcel symbology and sample domestic‑mail data
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "98.34.123456.12345678"))
        {
            // Set the bar height to 40 pixels as required
            generator.Parameters.Barcode.BarHeight.Pixels = 40;

            // Set the X dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}