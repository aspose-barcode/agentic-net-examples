// Title: Read PNG Australia Post barcode with NTable encoding and display its type name
// Description: This example reads a PNG image containing an Australia Post barcode, configures the reader to interpret customer information using the NTable encoding, and prints the barcode's CodeTypeName.
// Category-Description: Demonstrates Aspose.BarCode generation and recognition for Australia Post symbology. It uses BarcodeGenerator to create a sample barcode with specific encoding settings, and BarCodeReader to decode the image while customizing decoding options via BarcodeSettings. Typical use cases include generating barcodes for postal services and reading them in automated processing pipelines, where developers often need to control encoding tables and retrieve barcode metadata.
// Prompt: Read a PNG barcode, set CustomerInformationInterpretingType to NTable, and output CodeTypeName.
// Tags: barcode, australia post, ntable, png, reading, generation, aspose.barcode, decode, encode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates an Australia Post barcode with NTable encoding,
/// reads it back, and outputs the detected barcode type name.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory to store the generated barcode image
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(tempDir);

        // Full path for the PNG image that will hold the barcode
        string imagePath = Path.Combine(tempDir, "AustraliaPostNTable.png");

        // If the image does not exist, generate a sample Australia Post barcode using NTable encoding
        if (!File.Exists(imagePath))
        {
            // Create a barcode generator for Australia Post symbology with sample data
            using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "620123456701234"))
            {
                // Set visual parameters
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Parameters.Barcode.BarHeight.Pixels = 50;

                // Configure the encoding table to NTable for customer information
                generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;

                // Save the generated barcode as a PNG file
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Initialize a barcode reader for the generated PNG, specifying Australia Post as the decode type
        using (var reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            // Ensure the reader interprets customer information using the NTable encoding
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;

            // Iterate through all detected barcodes and output their type names
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeTypeName:{result.CodeTypeName}");
            }
        }
    }
}