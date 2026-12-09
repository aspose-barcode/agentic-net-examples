// Title: Generate Aztec barcode with reader initialization and save as PNG
// Description: Demonstrates how to enable hardware reader initialization for an Aztec barcode, generate it with sample text, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating barcodes for printing, embedding in documents, or preparing images for scanning devices. Developers often need to configure barcode parameters such as reader initialization to ensure optimal scanner compatibility.
// Prompt: Activate hardware reader initialization by setting IsReaderInitialization to true, generate barcode with text, and save PNG.
// Tags: aztec, barcode, generation, reader-initialization, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Aztec barcode, enables reader initialization,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecReaderInit.png");

        // Initialize the barcode generator with Aztec symbology and sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "SampleText"))
        {
            // Enable hardware reader initialization to improve scanner performance.
            generator.Parameters.Barcode.Aztec.IsReaderInitialization = true;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}