// Title: Generate a DataMatrix barcode image and save as PNG
// Description: This example creates a DataMatrix barcode from a text string and writes the PNG image to a temporary folder.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for DataMatrix symbology, covering the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. Typical scenarios include creating barcode images in web APIs, desktop apps, or batch processes where developers need to output PNG files for scanning or display.
// Prompt: Expose a REST endpoint that accepts text and returns a DataMatrix barcode image in PNG format.
// Tags: datamatrix, barcode, generation, png, aspose.barcode, rest, api, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a console demonstration of generating a DataMatrix barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates a DataMatrix barcode image and saves it to a temporary location.
    /// </summary>
    static void Main()
    {
        // In a real application this would be a REST endpoint.
        // The snippet runner cannot host a web server, so we demonstrate the core logic.

        // Define the text to encode in the DataMatrix barcode.
        string codeText = "SampleDataMatrix";

        // Prepare a temporary directory to store the generated image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(outputDir, "datamatrix.png");

        // Initialize the barcode generator with DataMatrix symbology and the input text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Set the X-dimension (module size) in pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}