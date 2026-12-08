// Title: Create Data Matrix barcode with C40 encoding and aspect ratio 1, saved as GIF
// Description: Demonstrates how to generate a Data Matrix barcode using Aspose.BarCode, set the aspect ratio to 1, use C40 encoding mode, and save the image as a GIF file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of the BarcodeGenerator class together with EncodeTypes, DataMatrixEncodeMode, and BarCodeImageFormat to produce Data Matrix symbols. Typical scenarios include creating compact, high‑density barcodes for inventory, manufacturing, or logistics where C40 encoding reduces data size. Developers often need to adjust symbol properties such as aspect ratio and encoding mode before exporting to common image formats.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.AspectRatio set to 1, EncodeMode set to C40, and save as GIF.
// Tags: data matrix, barcode generation, c40 encoding, aspect ratio, gif, aspose.barcode, .net

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of generating a Data Matrix barcode with specific parameters using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and saves it as a GIF.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "datamatrix_c40.gif";

        // Initialize the generator for a Data Matrix barcode with the text "Sample"
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the Data Matrix aspect ratio to 1 (square modules)
            generator.Parameters.Barcode.DataMatrix.AspectRatio = 1;

            // Choose C40 encoding mode to compress alphanumeric data
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.C40;

            // Save the generated barcode as a GIF image
            generator.Save(outputPath, BarCodeImageFormat.Gif);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}