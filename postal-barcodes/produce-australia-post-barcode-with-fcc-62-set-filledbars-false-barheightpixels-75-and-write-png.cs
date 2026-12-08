// Title: Generate Australia Post barcode with FCC 62 and custom settings
// Description: Demonstrates creating an Australia Post (FCC 62) barcode, disabling filled bars, setting a 75‑pixel bar height, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as X‑dimension, bar height, filled bars, and encoding tables using the BarcodeGenerator class. Typical use cases include generating shipping labels, postal codes, and custom barcode images for integration into documents or web applications. Developers often need to customize visual appearance and encoding specifics for various symbologies, and this snippet shows the essential API calls.
// Prompt: Produce an Australia Post barcode with FCC 62, set FilledBars false, BarHeight.Pixels 75, and write PNG.
// Tags: australia post, barcode, generation, png, aspose.barcode, filledbars, barheight

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Australia Post barcode (FCC 62) with custom visual settings
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output directory, configures the barcode,
    /// and writes the resulting image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output folder relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            // Create the folder if it does not already exist
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "AustraliaPostFCC62.png");

        // FCC 62 barcode data: 8‑digit sorting code followed by short customer info (CTable)
        string codeText = "6201234567AB";

        // Initialize the barcode generator with the Australia Post symbology and the data string
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Optional: set the module (X) size in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Set the bar height to 75 pixels as required
            generator.Parameters.Barcode.BarHeight.Pixels = 75f;

            // Disable filled bars to produce empty (non‑filled) bars
            generator.Parameters.Barcode.FilledBars = false;

            // Use the CTable encoding for the customer information portion of the barcode
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}