// Title: Generate Codabar barcode with custom start/stop symbols
// Description: Demonstrates how to set Codabar start symbol to C and stop symbol to D, then generate a PNG barcode image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and Codabar parameters. Developers often need to customize start/stop symbols for Codabar symbology in retail or logistics applications, and this snippet shows the typical workflow of configuring parameters and saving the result as an image.
// Prompt: Set Codabar start symbol to C and stop symbol to D, then generate barcode with sample data.
// Tags: codabar, start-symbol, stop-symbol, barcode-generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Codabar barcode with custom start and stop symbols using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary output folder, configures the barcode generator,
    /// sets Codabar start/stop symbols, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Create a unique temporary directory for the output image
        string outputDir = Path.Combine(Path.GetTempPath(), "CodabarSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define the full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "Codabar_C_D.png");

        // Initialize the barcode generator with Codabar symbology and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12345"))
        {
            // Set the start symbol to 'C' and stop symbol to 'D'
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.C;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}