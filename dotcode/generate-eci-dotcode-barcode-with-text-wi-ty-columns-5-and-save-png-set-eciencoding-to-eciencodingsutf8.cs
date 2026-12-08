// Title: Generate an ECI DotCode barcode with UTF-8 text
// Description: Demonstrates creating a DotCode barcode using ECI encoding (UTF-8) for the text "Święty" and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.DotCode, configuring DotCode parameters such as columns, encode mode, and ECI encoding. Developers often need to generate high‑density 2‑D barcodes with international characters, and this snippet illustrates the typical API classes (BarcodeGenerator, EncodeTypes, DotCodeEncodeMode, ECIEncodings) and workflow for saving the result to an image file.
// Prompt: Generate an ECI DotCode barcode with text 'Święty', columns 5, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, utf8, barcode generation, png, aspnet, aspose.barcode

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
    /// Entry point. Creates the barcode, configures DotCode parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCode_ECI.png");
        try
        {
            // Initialize the generator with DotCode symbology and the desired text
            using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Święty"))
            {
                // Set the number of columns for the DotCode matrix
                generator.Parameters.Barcode.DotCode.Columns = 5;
                // Use ECI (Extended Channel Interpretation) mode to support Unicode characters
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
                // Specify UTF‑8 as the ECI encoding
                generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;
                // Save the generated barcode as a PNG image
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
            // Inform the user where the file was saved
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during generation
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}