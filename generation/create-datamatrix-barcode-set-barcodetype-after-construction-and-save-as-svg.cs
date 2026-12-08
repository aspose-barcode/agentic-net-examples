// Title: Generate DataMatrix barcode and save as SVG
// Description: Demonstrates creating a DataMatrix barcode, changing its type after construction, and saving the result as an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to produce barcodes. Typical use cases include generating machine‑readable symbols for inventory, shipping, or authentication, and exporting them to vector formats like SVG for web or print. Developers often need to customize barcode parameters (e.g., dimensions) and handle format‑specific saving, which this snippet showcases.
// Prompt: Create a DataMatrix barcode, set BarcodeType after construction, and save as SVG.
// Tags: datamatrix, barcode, generation, svg, aspose.barcode, encodetypes

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a DataMatrix barcode and saves it as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a BarcodeGenerator, configures it for DataMatrix,
    /// sets encoding parameters, and writes the barcode to an SVG file.
    /// </summary>
    static void Main()
    {
        // Output file name for the generated SVG barcode
        const string outputPath = "datamatrix.svg";

        // Initialize the generator with a placeholder type (Code39) and sample text.
        // The actual barcode type will be changed to DataMatrix after construction.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code39, "Sample"))
        {
            // Change the barcode symbology to DataMatrix
            generator.BarcodeType = EncodeTypes.DataMatrix;

            // Set the actual text to be encoded in the DataMatrix symbol
            generator.CodeText = "Aspose DataMatrix";

            // Example of customizing a barcode parameter: set X-dimension (module size) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Attempt to save the barcode as an SVG file and report the outcome
            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (BarCodeException ex)
            {
                Console.WriteLine($"Failed to save barcode as SVG: {ex.Message}");
            }
        }
    }
}