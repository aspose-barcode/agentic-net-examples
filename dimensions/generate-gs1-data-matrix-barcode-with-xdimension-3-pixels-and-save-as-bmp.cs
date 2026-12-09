// Title: Generate GS1 Data Matrix barcode with custom XDimension
// Description: Demonstrates creating a GS1 Data Matrix barcode, setting its X-dimension to 3 pixels, and saving it as a BMP image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode parameters such as XDimension for GS1 Data Matrix symbology. It uses the BarcodeGenerator class and related parameter objects to customize output, a common task for developers needing precise barcode sizing for printing or scanning applications.
// Prompt: Generate a GS1 Data Matrix barcode with XDimension 3 pixels and save as BMP.
// Tags: gs1datamatrix, xdimension, bmp, barcode generation, aspose.barcode, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Data Matrix barcode with a specific X-dimension and saving it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its X-dimension, saves the image, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file path.
        string outputPath = "gs1datamatrix.bmp";

        // GS1 Data Matrix payload with Application Identifier (01) for GTIN.
        string codeText = "(01)12345678901231";

        // Initialize the barcode generator with GS1 Data Matrix symbology and the payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the X-dimension (module size) to 3 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a BMP image.
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"GS1 Data Matrix barcode saved to {outputPath}");
    }
}