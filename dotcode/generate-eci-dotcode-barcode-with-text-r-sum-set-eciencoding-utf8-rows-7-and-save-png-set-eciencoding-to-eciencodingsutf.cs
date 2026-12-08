// Title: Generate an ECI DotCode barcode with UTF-8 text and save as PNG
// Description: Demonstrates how to create a DotCode barcode using ECI encoding (UTF‑8) for the text "Résumé", configure the number of rows, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator and DotCode parameters to produce ECI‑encoded symbols. Developers often need to encode Unicode text in barcodes such as DotCode, set specific layout options like rows, and save the output in common image formats. The snippet shows typical steps for configuring EncodeTypes, ECIEncodings, and image export with BarCodeImageFormat.
// Prompt: Generate an ECI DotCode barcode with text 'Résumé', set ECIEncoding UTF8, rows 7, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Entry point for the DotCode ECI barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a DotCode barcode with UTF‑8 ECI encoding, configures rows, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        try
        {
            // Initialize the barcode generator for DotCode symbology with the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Résumé"))
            {
                // Set DotCode specific parameters:
                // - Use ECI encoding mode.
                // - Specify UTF‑8 as the ECI encoding.
                // - Define the number of rows in the symbol.
                generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
                generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;
                generator.Parameters.Barcode.DotCode.Rows = 7;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during barcode generation.
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }
    }
}