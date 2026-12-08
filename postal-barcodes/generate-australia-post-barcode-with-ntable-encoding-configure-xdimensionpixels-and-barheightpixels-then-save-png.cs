// Title: Generate Australia Post NTable Barcode and Save as PNG
// Description: Creates an Australia Post barcode using the NTable encoding, sets specific dimensions, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode generation for Australia Post symbology, covering configuration of XDimension, BarHeight, and encoding tables. This example belongs to the barcode generation category, illustrating use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Developers often need to customize module size and select specific encoding tables when creating postal barcodes for printing or integration.
// Prompt: Generate an Australia Post barcode with NTable encoding, configure XDimension.Pixels and BarHeight.Pixels, then save PNG.
// Tags: australia post barcode, ntable encoding, xdimension, barheight, png output, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Australia Post barcode with NTable encoding and saves it as a PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode, configures its appearance, and writes the PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostNTable.png");

        // Ensure the output directory exists; create it if necessary
        string outputDir = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Initialize the barcode generator for Australia Post symbology with the sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "590123456701234"))
        {
            // Configure the module (X) dimension in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Configure the bar height in pixels
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Select the NTable encoding table for Australian Post barcodes
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}