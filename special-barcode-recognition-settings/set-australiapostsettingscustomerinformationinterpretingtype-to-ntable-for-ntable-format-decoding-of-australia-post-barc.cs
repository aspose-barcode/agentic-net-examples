// Title: Decode Australia Post barcode using NTable format
// Description: Demonstrates generating an Australia Post barcode with NTable encoding and decoding it by configuring CustomerInformationInterpretingType to NTable.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for extracting data. Typical scenarios include postal automation, logistics, and inventory systems where Australia Post barcodes must be encoded and decoded in specific formats such as NTable. Developers often work with EncodeTypes, DecodeType, and settings classes like AustraliaPostSettings to control encoding/decoding behavior.
// Prompt: Set AustraliaPostSettings.CustomerInformationInterpretingType to NTable for NTable format decoding of Australia Post barcodes.
// Tags: australia post, barcode generation, barcode recognition, ntable, encoding, decoding, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Generates an Australia Post barcode with NTable encoding, decodes it using NTable format,
/// and cleans up temporary files. Demonstrates the use of Aspose.BarCode generation and
/// recognition APIs for postal barcode handling.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary folder, generates a barcode,
    /// reads it with NTable decoding, outputs the results, and removes temporary files.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary folder and define the output barcode path
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "AustraliaPostNTable.png");

        // --------------------------------------------------------------
        // Generate an Australia Post barcode using NTable encoding settings
        // --------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "620123456701234"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------
        // Verify that the barcode image file was successfully created
        // --------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------
        // Read the barcode and configure the reader to interpret Customer
        // Information using the NTable format
        // --------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;

            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // --------------------------------------------------------------
        // Clean up temporary files (optional)
        // --------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignoring any cleanup errors to avoid interrupting the flow
        }
    }
}