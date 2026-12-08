// Title: Read all supported barcodes from a JPEG image using BarCodeReader
// Description: Demonstrates generating a Code128 barcode, saving it as JPEG, then using BarCodeReader with DecodeType.AllSupportedTypes to detect any barcodes in the image and output a text summary.
// Category-Description: This example belongs to the Aspose.BarCode reading category, showcasing how to work with BarCodeReader, DecodeType, and BarcodeGenerator to recognize barcodes in image files. Typical use cases include batch processing of scanned documents, validating product labels, or extracting data from photos. Developers often need to detect multiple symbologies in a single image, and this snippet illustrates the common pattern for such scenarios.
// Prompt: Use BarCodeReader with JPEG file, set DecodeType to AllSupportedTypes, read barcodes, write text summary.
// Tags: barcode, barcode recognition, jpeg, allsupportedtypes, aspose.barcode, barcodereader, barcodegenerator, csharp, console

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating a barcode image and reading all supported barcode types from it using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode JPEG, reads it with BarCodeReader (AllSupportedTypes), and prints results.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for the sample image
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string imagePath = Path.Combine(tempFolder, "sample.jpg");

        // Generate a sample barcode image (Code128) and save as JPEG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Read barcodes from the JPEG file using AllSupportedTypes
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            BarCodeResult[] results = reader.ReadBarCodes();

            Console.WriteLine($"Barcodes found: {results.Length}");
            foreach (BarCodeResult result in results)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}