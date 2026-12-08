// Title: Generate GS1 Code 128 barcode with AI data and save as PNG
// Description: Demonstrates creating a GS1 Code 128 barcode containing Application Identifier (AI) data and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator with EncodeTypes.GS1Code128. Developers often need to encode GS1 AI data for product identification, inventory, and logistics; the key API classes include BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. The snippet illustrates setting barcode dimensions and exporting the result to a common image format.
// Prompt: Generate a GS1 Code 128 barcode with AI data and save as a PNG image file.
// Tags: gs1,code128,barcode,generation,png,image,aspose.barcode,barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Code 128 barcode with AI data and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode and writes it to the file system.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "GS1Code128.png");

        // Example GS1 AI data: (01) GTIN-14 and (21) serial number
        string codeText = "(01)12345678901231(21)ABC123";

        try
        {
            // Initialize generator with GS1 Code 128 symbology and the AI data
            using (var generator = new BarcodeGenerator(EncodeTypes.GS1Code128, codeText))
            {
                // Set X-dimension (module width) to 2 pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 2f;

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