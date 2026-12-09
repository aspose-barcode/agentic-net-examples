// Title: Generate DotCode barcode with Unicode text in Auto mode
// Description: This example creates a DotCode barcode containing the Chinese characters '你好', configures it to use Auto encoding mode with UTF-8 ECI, sets the column count to 11, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation for 2‑D symbologies. It showcases the use of BarcodeGenerator, EncodeTypes, DotCodeEncodeMode, and ECIEncodings to produce a DotCode barcode. Typical scenarios include creating machine‑readable labels for inventory, packaging, or tracking where Unicode data and specific layout parameters are required. Developers often need to adjust encoding modes, column settings, and output formats, making this example a useful reference for similar barcode generation tasks.
// Prompt: Generate a DotCode barcode in Auto mode with Unicode text '你好', set columns to 11, and save PNG. Use ECIEncodings.UTF8 in Auto mode.
// Tags: dotcode, barcode, generation, png, eci, utf8, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with Unicode text using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures encoding, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");

        // Initialize the barcode generator for DotCode symbology with the Unicode text "你好".
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "你好"))
        {
            // Set the DotCode encoding mode to Auto, allowing the library to choose the optimal mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Specify UTF‑8 as the ECI (Extended Channel Interpretation) encoding for Unicode support.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Define the number of columns in the DotCode matrix (11 columns).
            generator.Parameters.Barcode.DotCode.Columns = 11;

            // Save the generated barcode image as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}