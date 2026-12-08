// Title: Generate Code128 barcode with FNC2 symbol and save as PNG
// Description: Demonstrates creating a Code128 barcode that contains only the FNC2 control character and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128. Developers often need to embed special function characters like FNC2 in barcodes for industry-specific applications such as shipping or inventory systems. The snippet shows setting basic parameters and exporting the result to a common image format.
// Prompt: Generate a Code128 barcode containing only FNC2 symbol and save as PNG image.
// Tags: code128, fnc2, barcode generation, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode containing only the FNC2 symbol and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define output file name and full path
        string fileName = "code128_fnc2.png";
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);

        // Unicode character representing FNC2 in Code128 (value 202)
        string fnc2 = "\u00CA";

        // Initialize the barcode generator with Code128 symbology and the FNC2 character
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, fnc2))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}