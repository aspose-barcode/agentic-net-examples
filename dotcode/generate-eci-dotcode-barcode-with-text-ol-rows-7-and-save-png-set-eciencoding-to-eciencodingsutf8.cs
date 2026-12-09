// Title: Generate an ECI DotCode barcode with UTF-8 text
// Description: Demonstrates creating a DotCode barcode using ECI encoding (UTF‑8) for the text "Olé", configuring rows, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with DotCode symbology, set ECI encoding, and customize barcode parameters such as rows. Developers working with 2‑D barcodes often need to encode Unicode text, adjust symbol size, and export images for integration into documents or web pages.
// Prompt: Generate an ECI DotCode barcode with text 'Olé', rows 7, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, utf8, barcode generation, png, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with ECI UTF‑8 encoding and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures ECI settings, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Initialize the barcode generator for DotCode symbology with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Olé"))
        {
            // Set the encoding mode to ECI (Extended Channel Interpretation)
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            // Specify UTF‑8 as the ECI encoding to correctly represent the character 'é'
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;
            // Configure the number of rows in the DotCode symbol
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}