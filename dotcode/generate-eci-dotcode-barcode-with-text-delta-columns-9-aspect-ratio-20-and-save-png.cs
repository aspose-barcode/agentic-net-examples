// Title: Generate ECI DotCode barcode and save as PNG
// Description: Demonstrates creating an ECI DotCode barcode with the text "Delta", configuring columns and aspect ratio, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with DotCode symbology. It covers setting specific DotCode parameters such as columns, aspect ratio, and ECI encoding, which are common tasks when creating high‑density 2‑D barcodes for multilingual data. Developers looking for barcode creation, customization, and image export patterns can reference this snippet.
/// Prompt: Generate an ECI DotCode barcode with text 'Delta', columns 9, aspect ratio 2.0, and save PNG.
/// Tags: dotcode, eci, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an ECI DotCode barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the output directory, configures the barcode generator, and writes the image file.
    /// </summary>
    static void Main()
    {
        // Determine the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);
        // Build the full file path for the PNG image
        string outputPath = Path.Combine(outputDir, "DeltaDotCode.png");

        // Initialize the barcode generator with DotCode symbology and the data "Delta"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Delta"))
        {
            // Set the number of columns in the DotCode matrix
            generator.Parameters.Barcode.DotCode.Columns = 9;
            // Set the aspect ratio (height/width) of the barcode
            generator.Parameters.Barcode.DotCode.AspectRatio = 2.0f;
            // Configure the encode mode to use ECI (Extended Channel Interpretation)
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            // Specify UTF-8 as the ECI encoding for the data
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}