// Title: Generate DotCode barcode with auto encoding and handle unsupported characters
// Description: Demonstrates creating a DotCode barcode using Aspose.BarCode with auto encoding mode, saving it as PNG, and handling errors for characters not supported by the selected encoding.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DotCode symbology. It shows how to configure encoding mode, set ECI encoding, and catch exceptions when the input contains characters that cannot be encoded. Developers working with 2D barcodes often need to generate DotCode images for inventory or tracking systems while ensuring proper error handling for unsupported Unicode characters.
// Prompt: Implement error handling for unsupported characters when generating DotCode in Auto encoding mode.
// Tags: dotcode, barcode, generation, error-handling, auto-encoding, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DotCode barcode with auto encoding and handling unsupported characters.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a DotCode barcode, saves it as PNG, and reports any generation errors.
    /// </summary>
    static void Main()
    {
        // Define output directory in the system's temporary folder and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "DotCodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "dotcode.png");

        // Sample text containing characters that may not be supported by the chosen ECI encoding
        string codeText = "犬Right狗";

        // Initialize the barcode generator for DotCode symbology with the provided text
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codeText))
        {
            // Set encoding mode to Auto so the generator chooses the best encoding automatically
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Specify the ECI encoding (ISO-8859-1) to be used when possible
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_1;

            try
            {
                // Attempt to save the barcode image as PNG
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Catch and display any errors, such as unsupported characters for the selected encoding
                Console.WriteLine($"Error generating barcode: {ex.Message}");
            }
        }
    }
}