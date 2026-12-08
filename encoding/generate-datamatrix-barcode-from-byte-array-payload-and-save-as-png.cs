// Title: Generate DataMatrix barcode from byte array and save as PNG
// Description: Demonstrates creating a DataMatrix barcode using a binary payload and saving it as a PNG image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DataMatrix. It shows setting module size, binary encode mode, and adding human‑readable text—common tasks when generating 2‑D barcodes for inventory, tracking, or data‑matrix applications.
// Prompt: Generate a DataMatrix barcode from byte array payload and save as PNG.
// Tags: datamatrix, binary, png, barcodegenerator, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a DataMatrix barcode from a byte array and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a DataMatrix barcode using binary encoding and writes the image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Define a sample byte array payload to encode.
        byte[] payload = new byte[] { 0xFF, 0xFE, 0xFD, 0xFC, 0xFB, 0xFA, 0xF9 };

        // Build the full output path in the system's temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "DataMatrixBarcode.png");

        // Create a BarcodeGenerator for the DataMatrix symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the size of a single module (pixel) in the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 8;

            // Provide the binary payload and specify binary encoding mode.
            generator.SetCodeText(payload);
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Optional: add human‑readable text displayed below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Binary mode";

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}