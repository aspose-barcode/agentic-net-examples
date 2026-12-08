// Title: Generate Data Matrix barcode with text encoding and custom aspect ratio
// Description: Demonstrates how to create a Data Matrix barcode using Aspose.BarCode, set the encoding mode to Text, adjust the aspect ratio to 0.75, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class and its Parameters property to configure Data Matrix settings such as EncodeMode and AspectRatio. Typical use cases include generating machine‑readable Data Matrix symbols for inventory, packaging, or tracking applications where specific encoding and visual dimensions are required. Developers often need to customize these parameters to meet industry standards or visual design constraints.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to Text, AspectRatio set to 0.75, and save as PNG.
// Tags: data matrix, encode mode, aspect ratio, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with text encoding and a custom aspect ratio, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrix_Text_AspectRatio075.png");

        // Initialize the barcode generator for Data Matrix with the desired text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample Text"))
        {
            // Set encoding mode to Text to treat the input as plain characters
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Text;

            // Adjust the visual aspect ratio of the generated symbol to 0.75
            generator.Parameters.Barcode.DataMatrix.AspectRatio = 0.75f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}