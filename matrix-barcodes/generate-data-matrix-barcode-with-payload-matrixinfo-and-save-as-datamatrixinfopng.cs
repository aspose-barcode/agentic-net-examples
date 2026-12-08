// Title: Generate Data Matrix barcode and save as PNG
// Description: Creates a Data Matrix barcode with the text "MatrixInfo" and writes it to a PNG file.
// Category-Description: This example demonstrates the Aspose.BarCode generation API for creating 2‑D barcodes. It uses the EncodeTypes enumeration and BarcodeGenerator class to encode data into a Data Matrix symbol, a common choice for inventory, tracking, and compact data storage. Developers working with barcode creation typically configure parameters such as module size, image format, and output location, then invoke the Save method to produce the final image.
// Prompt: Generate a Data Matrix barcode with payload "MatrixInfo" and save as DataMatrixInfo.png.
// Tags: data matrix, barcode generation, png, aspose.barcode, encode types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates how to generate a Data Matrix barcode using Aspose.BarCode and save it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes a confirmation message to the console.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "DataMatrixInfo.png";

        // Create a BarcodeGenerator for Data Matrix with the desired payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "MatrixInfo"))
        {
            // Optional: set the module (pixel) size for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode image in PNG format.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"Data Matrix barcode saved to {outputFile}");
    }
}