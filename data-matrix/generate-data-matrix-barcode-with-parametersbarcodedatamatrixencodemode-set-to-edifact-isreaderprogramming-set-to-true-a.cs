// Title: Generate Data Matrix barcode with EDIFACT encoding and reader programming
// Description: Demonstrates creating a Data Matrix barcode using EDIFACT encode mode and enabling reader programming, then saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. It covers setting specific Data Matrix parameters such as EncodeMode and IsReaderProgramming, which are common when developers need to produce machine‑readable barcodes for logistics, inventory, or packaging applications. Typical use cases include generating barcodes that conform to industry standards and customizing encoding behavior.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to EDIFACT, IsReaderProgramming set to true, and save as PNG.
// Tags: data matrix, barcode generation, edifact, reader programming, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Data Matrix barcode with EDIFACT encoding
/// and reader programming enabled, then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the temporary file path where the PNG image will be saved.
        string outputPath = Path.Combine(Path.GetTempPath(), "DataMatrix_EDIFACT.png");

        // Initialize the barcode generator for Data Matrix with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleText"))
        {
            // Set the Data Matrix encoding mode to EDIFACT.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.EDIFACT;

            // Enable reader programming to embed additional information for scanners.
            generator.Parameters.Barcode.DataMatrix.IsReaderProgramming = true;

            // Save the generated barcode as a PNG file to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}