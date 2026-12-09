// Title: Generate ECI DotCode barcode and save as PNG
// Description: Creates a DotCode barcode using ECI encoding with the text 'DataF', configures rows and columns, and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. It shows setting ECI encoding, customizing matrix dimensions, and exporting the result to a common image format. Developers working with 2‑D barcodes such as DotCode often need to control encoding modes and layout parameters for integration into packaging, logistics, or inventory systems.
// Prompt: Generate an ECI DotCode barcode with text 'DataF', rows 41, columns 80, and save PNG.
// Tags: dotcode, eci, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating an ECI DotCode barcode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures ECI mode, layout, and writes the file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Initialize the barcode generator with DotCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "DataF"))
        {
            // Enable ECI (Extended Channel Interpretation) encoding mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Configure the matrix size: 41 rows and 80 columns.
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;

            // Render and save the barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}