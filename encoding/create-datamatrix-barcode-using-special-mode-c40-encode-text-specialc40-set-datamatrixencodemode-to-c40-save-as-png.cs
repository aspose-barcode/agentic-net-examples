// Title: Generate a DataMatrix barcode in C40 mode and save as PNG
// Description: Demonstrates how to create a DataMatrix barcode using the C40 encoding mode, encode the text "SPECIALC40", and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to produce specialized DataMatrix barcodes. Developers often need to customize encoding modes for compact data representation in logistics, inventory, and manufacturing applications. The snippet shows typical steps for configuring barcode parameters and exporting the image.
// Prompt: Create a DataMatrix barcode using special mode C40, encode text "SPECIALC40", set DataMatrix.EncodeMode to C40, save as PNG.
// Tags: datamatrix, c40, encode-mode, png, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode in C40 mode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "SpecialC40.png";

        // Initialize the barcode generator with DataMatrix type and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SPECIALC40"))
        {
            // Set the module size (pixel dimension) for the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Configure the DataMatrix encoding mode to C40 for compact alphanumeric encoding.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.C40;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputFile, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been saved.
        Console.WriteLine($"DataMatrix barcode saved to {outputFile}");
    }
}