// Title: Generate Swiss Post Domestic Mail barcode and save as PNG
// Description: Demonstrates creating a Swiss Post Parcel barcode from a numeric string, customizing bar appearance, and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.SwissPostParcel. Developers commonly use these APIs to produce postal barcodes for mailing, adjust visual parameters like filled bars, X‑dimension, and bar height, and save the result in various image formats.
// Prompt: Generate a Swiss Post Domestic Mail barcode from numeric code "983412345612345679", set FilledBars false, and export PNG.
// Tags: swisspost, parcel, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Swiss Post Domestic Mail barcode and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "SwissPostDomestic.png");

        // The numeric code to encode in the barcode.
        string codeText = "983412345612345679";

        // Create a barcode generator for the Swiss Post Parcel symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, codeText))
        {
            // Configure visual parameters: unfilled bars, X dimension, and bar height.
            generator.Parameters.Barcode.FilledBars = false;
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.BarHeight.Pixels = 40;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}