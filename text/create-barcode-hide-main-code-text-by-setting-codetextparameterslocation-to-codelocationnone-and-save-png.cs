// Title: Generate Code128 barcode with hidden code text and save as PNG
// Description: This example creates a Code128 barcode, hides the human‑readable code text, and saves the image as a PNG file.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class. It shows how to configure CodeTextParameters to suppress the displayed code text, a common requirement when the visual text is not needed for scanning. Developers working with barcode creation, especially for printing or embedding in UI without showing the code string, will find this pattern useful. Key API classes include BarcodeGenerator, EncodeTypes, CodeTextParameters, and BarCodeImageFormat.
// Prompt: Create a barcode, hide main code text by setting CodeTextParameters.Location to CodeLocation.None, and save PNG.
// Tags: code128, barcode, hide-code-text, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, hides the code text, and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the desired code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Hide the human‑readable code text by setting its location to None.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}