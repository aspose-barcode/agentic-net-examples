// Title: Generate DotCode barcode with 9 columns and save as PNG
// Description: Demonstrates configuring DotCodeParameters.Columns to 9, generating a DotCode barcode in default Auto mode, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DotCode. It illustrates typical tasks such as setting symbology-specific parameters, creating a barcode image, and exporting it in a common raster format. Developers working with barcode creation, especially DotCode, often need to adjust layout options and produce PNG files for web or print use.
// Prompt: Configure DotCodeParameters.Columns to 9, generate barcode with default Auto mode, and save as PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DotCode barcode with a specific column count and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeColumns9.png");

        // Initialize the BarcodeGenerator with DotCode symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Set the number of columns for the DotCode barcode to 9.
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}