// Title: Generate an ECI DotCode barcode with UTF-8 encoding
// Description: Demonstrates creating a DotCode barcode containing the text "München", using ECI encoding (UTF-8) and a custom column count, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure DotCode specific parameters such as EncodeMode, ECIEncoding, and Columns. Developers working with high-density 2-D barcodes can use these APIs to produce machine-readable symbols for multilingual data. Typical use cases include encoding Unicode text for inventory, ticketing, or logistics applications.
// Prompt: Generate an ECI DotCode barcode with text 'München', set ECIEncoding UTF8, columns 9, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, utf8, barcode generation, png, aspnet.barcode, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with ECI UTF-8 encoding and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures DotCode parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeMuenchen.png");

        // Initialize the barcode generator with DotCode symbology and the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "München"))
        {
            // Set DotCode to use ECI encoding mode
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            // Specify UTF-8 as the ECI encoding
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;
            // Define the number of columns for the DotCode matrix
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}