// Title: DataMatrix Barcode Generation with Auto Encoding Mode
// Description: Demonstrates how to generate a DataMatrix barcode using Aspose.BarCode with the encoding mode set to Auto, allowing the engine to select the optimal symbol size.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology. It shows how to configure the DataMatrixEncodeMode to Auto using the BarcodeGenerator class, a common requirement when developers need the library to automatically determine the best symbol size for given data. Typical use cases include creating compact DataMatrix images for labeling, inventory, or mobile scanning applications.
// Prompt: Set DataMatrix encoding mode to Auto to let the engine choose the optimal symbol size.
// Tags: datamatrix, barcode, encoding mode, auto, aspnet, aspnetcore, aspose.barcode, image, png, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with Auto encoding mode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates and saves a DataMatrix barcode image with automatic size selection.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrixAuto.png");
        // Text to encode in the DataMatrix barcode
        string codeText = "Aspose DataMatrix Auto Mode";

        // Create a BarcodeGenerator for DataMatrix symbology with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Explicitly set the DataMatrix encoding mode to Auto (default behavior)
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Auto;

            // Optionally adjust the module (pixel) size of the barcode
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image to the output path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}