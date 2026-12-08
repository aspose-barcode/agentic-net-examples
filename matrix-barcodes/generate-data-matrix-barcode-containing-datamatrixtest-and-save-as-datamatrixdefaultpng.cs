// Title: Generate Data Matrix barcode and save as PNG
// Description: Demonstrates creating a Data Matrix barcode with the text "DataMatrixTest" and saving it to a PNG file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to use the BarcodeGenerator class with EncodeTypes.DataMatrix to produce a Data Matrix symbology image. Typical use cases include encoding small amounts of data for inventory, tracking, or labeling, where developers need to generate barcode images programmatically and save them in common formats such as PNG.
// Prompt: Generate a Data Matrix barcode containing "DataMatrixTest" and save as DataMatrixDefault.png.
// Tags: datamatrix, barcode, generation, png, aspose.barcode, encode, image

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        string outputPath = "DataMatrixDefault.png";

        // Initialize the barcode generator with Data Matrix symbology and the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "DataMatrixTest"))
        {
            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Data Matrix barcode saved to {Path.GetFullPath(outputPath)}");
    }
}