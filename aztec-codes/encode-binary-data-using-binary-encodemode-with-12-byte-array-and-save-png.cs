// Title: Encode binary data to DataMatrix barcode and save as PNG
// Description: Demonstrates encoding a 12‑byte binary array using DataMatrix binary encode mode and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with DataMatrix symbology. It shows setting binary encode mode, customizing display text, and exporting the barcode to a PNG file—common tasks for developers needing compact, high‑density barcodes for binary payloads.
// Prompt: Encode binary data using Binary EncodeMode with a 12‑byte array and save PNG.
// Tags: datamatrix, binary encode, png, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple demonstration of generating a DataMatrix barcode from binary data
/// and saving the result as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Encodes a 12‑byte array in binary mode,
    /// configures display text, and writes the barcode image to a temporary folder.
    /// </summary>
    static void Main()
    {
        // Prepare binary data (12 bytes) to be encoded.
        byte[] binaryData = new byte[12] { 0xFF, 0xEE, 0xDD, 0xCC, 0xBB, 0xAA, 0x99, 0x88, 0x77, 0x66, 0x55, 0x44 };

        // Determine output folder (under the system temporary directory) and ensure it exists.
        string outputFolder = Path.Combine(Path.GetTempPath(), "BinaryEncodeDemo");
        Directory.CreateDirectory(outputFolder);

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputFolder, "binary.png");

        // Create a BarcodeGenerator for DataMatrix symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Assign the binary payload to the barcode.
            generator.SetCodeText(binaryData);

            // Switch the DataMatrix encode mode to Binary.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Binary;

            // Optional: set human‑readable text displayed alongside the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Binary mode";

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}