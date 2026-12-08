// Title: Generate GS1 DataMatrix barcode and save as PNG
// Description: Demonstrates creating a GS1 DataMatrix barcode with a specific payload and version, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on DataMatrix symbology with GS1 formatting. It showcases the use of BarcodeGenerator, EncodeTypes, and DataMatrixVersion classes to produce machine‑readable barcodes for inventory and logistics. Developers often need to customize version, dimensions, and output format when integrating barcode creation into .NET applications.
// Prompt: Generate a GS1 DataMatrix barcode with CodeText "(01)00000000000017(10)LOT1" and Version to DataMatrixVersion.ECC200_32x32, then save PNG. Use a fitting valid GS1 payload.
// Tags: gs1, datamatrix, barcode, generation, png, aspose.barcode, encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a GS1 DataMatrix barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "gs1datamatrix.png");

        // GS1 payload: (01)GTIN (10)Lot number.
        string codeText = "(01)00000000000017(10)LOT1";

        // Initialize the barcode generator with GS1 DataMatrix symbology and the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the DataMatrix version to a 32x32 module size (ECC200).
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;

            // Optional: increase the X dimension (module size) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}