// Title: Generate DataMatrix barcode with Unicode text in ECI mode
// Description: Demonstrates creating a DataMatrix barcode containing mixed English and Chinese characters using ECI encoding (UTF-8) and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Unicode support and ECI mode for DataMatrix symbology. It showcases the use of BarcodeGenerator, EncodeTypes, DataMatrixEncodeMode, and ECIEncodings to produce high‑density 2‑D barcodes suitable for international applications. Developers often need to embed multilingual data in barcodes while ensuring proper encoding for reliable scanning.
// Prompt: Generate a DataMatrix barcode with Unicode text "Hello世界" in ECI mode, set DataMatrix.ECIEncoding to UTF8, save as PNG.
// Tags: datamatrix, eci, unicode, png, generation, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with Unicode text using ECI encoding and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a BarcodeGenerator, configures ECI mode, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "datamatrix.png");

        // Initialize the generator with DataMatrix symbology and the Unicode text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Hello世界"))
        {
            // Enable ECI (Extended Channel Interpretation) mode for DataMatrix.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ECI;

            // Set the ECI encoding to UTF-8 to correctly represent Unicode characters.
            generator.Parameters.Barcode.DataMatrix.ECIEncoding = ECIEncodings.UTF8;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}