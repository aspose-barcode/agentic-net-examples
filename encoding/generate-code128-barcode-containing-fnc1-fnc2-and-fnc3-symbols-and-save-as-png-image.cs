// Title: Generate Code128 barcode with FNC1‑FNC3 symbols and save as PNG
// Description: Demonstrates creating a Code128 barcode that includes the FNC1, FNC2, and FNC3 function characters and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128. Developers often need to embed function characters (FNC1‑FNC3) for GS1 applications, and this snippet shows setting dimensions and exporting to common image formats like PNG.
// Prompt: Generate a Code128 barcode containing FNC1, FNC2, and FNC3 symbols and save as PNG image.
// Tags: code128, fnc, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code128 barcode with FNC characters and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code128FNC.png");

        // Build the barcode text: "Aspose" followed by FNC1, FNC2, FNC3 characters (Unicode 200‑202)
        string codeText = "Aspose" + ((char)200) + ((char)201) + ((char)202);

        // Initialize the generator with Code128 symbology and the prepared text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}