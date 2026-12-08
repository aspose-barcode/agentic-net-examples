// Title: Generate Swiss Post International Mail Barcode and Save as PNG
// Description: Demonstrates how to create a Swiss Post International Mail barcode using Aspose.BarCode, letting the library calculate the checksum automatically, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce postal barcodes, configure basic visual parameters, and export the image. Developers working with postal services, logistics, or document automation often need to generate barcodes for mailing labels, and this snippet illustrates the typical steps required.
// Prompt: Generate a Swiss Post International Mail barcode without checksum, let library add it, and save PNG.
// Tags: barcode, generation, swisspost, internationalmail, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Swiss Post International Mail barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Creates output folder, generates barcode, and saves image.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Environment.CurrentDirectory, "Output");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "SwissPostInternationalMail.png");

        // The data to encode; checksum will be added automatically by the library.
        string codeText = "RM99960501CH";

        // Initialize the barcode generator with the Swiss Post Parcel symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
        {
            // Set visual parameters: module size and bar height.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}