// Title: Australia Post barcode generation and CTable decoding example
// Description: Demonstrates generating an Australia Post barcode using CTable encoding and then decoding it with CTable interpretation.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for extracting information. Developers working with postal services often need to encode customer data in specific formats (e.g., CTable) and later decode it reliably; this snippet illustrates the typical workflow using key API classes like BarcodeGenerator, BarCodeReader, and related settings.
/// Prompt: Set AustraliaPostSettings.CustomerInformationInterpretingType to CTable for CTable format decoding of Australia Post barcodes.
/// Tags: barcode symbology, australia post, ctable, encoding, decoding, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Provides an example of generating an Australia Post barcode with CTable encoding
/// and decoding it using CTable interpretation.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, saves it to a temporary folder,
    /// then reads and decodes it using CTable settings.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AustraliaPostDemo");
        Directory.CreateDirectory(outputDir);
        string barcodePath = Path.Combine(outputDir, "AustraliaPostCTable.png");

        // Generate an Australia Post barcode with CTable encoding.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567ASPOSE"))
        {
            // Set visual parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Configure the encoding table to CTable.
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the barcode image as PNG.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Read the generated barcode and decode it using CTable interpretation.
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Apply CTable decoding settings.
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;

            // Iterate through detected barcodes and output their details.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }
    }
}