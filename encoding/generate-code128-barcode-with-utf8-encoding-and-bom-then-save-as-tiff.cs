// Title: Generate Code128 Barcode with UTF-8 BOM and Save as TIFF
// Description: Demonstrates creating a Code128 barcode using UTF-8 encoded text with a byte order mark (BOM) and saving the result as a TIFF image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Code128 to produce barcodes. Typical use cases include encoding product identifiers, shipping labels, or inventory data where UTF-8 text with BOM is required. Developers often need to set custom byte data for the barcode and export it to various image formats such as TIFF for high‑resolution printing.
// Prompt: Generate a Code128 barcode with UTF-8 encoding and BOM, then save as TIFF.
// Tags: code128, barcode, utf-8, bom, tiff, generation, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode from UTF-8 text with a BOM
/// and saves the barcode image as a TIFF file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.tiff");

        // Text to be encoded in the barcode.
        string text = "Sample Text";

        // ------------------------------------------------------------
        // Prepare UTF-8 byte array that includes the BOM (Byte Order Mark).
        // ------------------------------------------------------------
        byte[] bom = Encoding.UTF8.GetPreamble();               // UTF-8 BOM bytes
        byte[] textBytes = Encoding.UTF8.GetBytes(text);        // UTF-8 encoded text
        byte[] data = new byte[bom.Length + textBytes.Length];  // Combined array

        // Copy BOM and text bytes into the combined array.
        Buffer.BlockCopy(bom, 0, data, 0, bom.Length);
        Buffer.BlockCopy(textBytes, 0, data, bom.Length, textBytes.Length);

        // ------------------------------------------------------------
        // Create the barcode generator for Code128 and assign the byte data.
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, ""))
        {
            // Set the raw byte data (including BOM) as the barcode content.
            generator.SetCodeText(data);

            // Save the generated barcode as a TIFF image.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Code128 barcode saved to: {outputPath}");
    }
}