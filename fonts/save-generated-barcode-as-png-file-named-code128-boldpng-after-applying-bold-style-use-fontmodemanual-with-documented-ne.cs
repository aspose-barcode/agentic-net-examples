// Title: Generate a Code128 barcode with bold text and save as PNG
// Description: Demonstrates creating a Code128 barcode, applying a manual bold font style, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and FontMode to customize barcode appearance. Typical use cases include generating printable barcodes with specific styling for inventory, shipping, or retail applications. Developers often need to control font rendering and output formats when integrating barcode creation into .NET applications.
// Prompt: Save the generated barcode as a PNG file named "code128_bold.png" after applying bold style. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, png, fontmode, aspose.barcode, aspose.drawing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode with bold text and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a barcode, applies bold font style using manual font mode, and saves the result.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "code128_bold.png";

        // Initialize the barcode generator with Code128 symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Set font handling to manual to allow explicit style changes.
            generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
            // Apply bold style to the barcode text.
            generator.Parameters.Barcode.CodeTextParameters.Font.Style = FontStyle.Bold;

            // Save the generated barcode image as PNG.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode saved to {outputFile}");
    }
}