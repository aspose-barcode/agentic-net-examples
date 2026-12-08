// Title: Read Australia Post CTable barcode from PNG image
// Description: Demonstrates generating an Australia Post barcode using CTable encoding, saving it as PNG, then reading it back with CTable decoding while disabling the ending filling pattern ignore option.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating Australia Post barcodes, BarCodeReader for decoding, and specific settings like CustomerInformationInterpretingType and IgnoreEndingFillingPatternsForCTable. Developers working with postal barcodes, custom encoding tables, or needing raw CodeText extraction can reference this pattern for similar implementations.
// Prompt: Read a PNG Australia Post barcode with CTable decoding, disable IgnoreEndingFillingPatternsForCTable, and retain raw CodeText.
// Tags: australia post, ctable, barcode generation, barcode recognition, png, aspose.barcode, encode types, decode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating and reading an Australia Post barcode using CTable encoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a temporary PNG barcode, reads it with specific CTable settings, and cleans up.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string imagePath = Path.Combine(tempDir, "AustraliaPostCTable.png");

        // Generate an Australia Post barcode with CTable encoding and save it as PNG
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567ASPOSE"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode using CTable decoding and disable the ending filling pattern ignore option
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;
            reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = false;

            BarCodeResult[] results = reader.ReadBarCodes();
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"CodeType: {result.CodeTypeName}");
                    Console.WriteLine($"CodeText: {result.CodeText}");
                }
            }
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}