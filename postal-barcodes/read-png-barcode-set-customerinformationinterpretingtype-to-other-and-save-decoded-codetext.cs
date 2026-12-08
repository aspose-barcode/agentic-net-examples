// Title: Read PNG Australia Post barcode with CustomerInformationInterpretingType set to Other
// Description: Generates an Australia Post barcode, saves it as a PNG file, reads the image back with CustomerInformationInterpretingType set to Other, and outputs the decoded CodeText.
// Category-Description: This example demonstrates Aspose.BarCode generation and recognition for Australia Post symbology. It uses BarcodeGenerator to create a barcode image and BarCodeReader to decode it, highlighting how to configure CustomerInformationInterpretingType. Developers working with postal barcodes often need to customize encoding/decoding settings for specific customer data formats.
// Prompt: Read a PNG barcode, set CustomerInformationInterpretingType to Other, and save decoded CodeText.
// Tags: australia post,barcode generation,barcode reading,customerinformationinterpretingtype,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating an Australia Post barcode, saving it as PNG,
/// reading it back with CustomerInformationInterpretingType set to Other,
/// and printing the decoded information.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the generation, decoding, and cleanup steps.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary directory and file path for the barcode image
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "AustraliaPostOther.png");

        // --------------------------------------------------------------------
        // Generate a sample Australia Post barcode with CustomerInformationInterpretingType set to Other
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567321032103210"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;               // Set module width
            generator.Parameters.Barcode.BarHeight.Pixels = 50;              // Set bar height
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.Other; // Configure encoding type
            generator.Save(barcodePath, BarCodeImageFormat.Png);              // Save as PNG
        }

        // --------------------------------------------------------------------
        // Verify that the barcode image was created successfully
        // --------------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode image and set decoding format to Other
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Apply the same CustomerInformationInterpretingType for decoding
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.Other;

            // Iterate through all detected barcodes (should be one) and output details
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directory
        // --------------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Suppress any cleanup exceptions to avoid breaking the example flow
        }
    }
}