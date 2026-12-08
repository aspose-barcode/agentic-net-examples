// Title: Generate DotCode barcode with custom rows and columns and save PNG
// Description: Demonstrates how to create an Auto DotCode barcode with specific row and column settings using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator and its Parameters to configure DotCode symbology. Developers often need to customize matrix dimensions for DotCode barcodes in inventory, tracking, or data matrix applications, and then export the result to common image formats like PNG. The snippet illustrates typical steps: initializing the generator, setting DotCode rows and columns, and saving the image.
// Prompt: Generate an Auto DotCode barcode with text 'RowsCols', rows 41, columns 80, and save PNG.
// Tags: dotcode, barcode generation, png, aspose.barcode, barcodegenerator, dotcode rows, dotcode columns

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with custom rows and columns and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures the barcode generator, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output folder inside the system temporary directory
        string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeBarCodeDemo");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);
        // Build the full path for the resulting PNG file
        string outputPath = Path.Combine(outputFolder, "DotCodeRows41Columns80.png");

        // Initialize the barcode generator for DotCode symbology with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "RowsCols"))
        {
            // Set custom matrix dimensions: 41 rows and 80 columns
            generator.Parameters.Barcode.DotCode.Rows = 41;
            generator.Parameters.Barcode.DotCode.Columns = 80;
            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}