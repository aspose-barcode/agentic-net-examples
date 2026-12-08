// Title: Generate a DataMatrix barcode in C40 mode and save as PNG
// Description: Demonstrates how to create a DataMatrix barcode using the C40 encoding mode, encode the text "C40EXAMPLE", and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology and advanced encoding options. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to produce high‑density barcodes, a common requirement for inventory, logistics, and manufacturing applications. Developers often need to select specific encode modes to optimize data size and readability.
// Prompt: Create a DataMatrix barcode using special mode C40, encode text "C40EXAMPLE", set DataMatrix.EncodeMode to C40, save as PNG.
// Tags: datamatrix, c40, encode-mode, png, aspose.barcode, barcode-generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a DataMatrix barcode using C40 encoding mode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixC40.png");

        // Create a BarcodeGenerator for DataMatrix with the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "C40EXAMPLE"))
        {
            // Set the DataMatrix encoding mode to C40 to achieve higher data density.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.C40;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}