// Title: Custom Decoding of Australia Post Barcodes with CustomerInformationInterpretingType set to Other
// Description: Demonstrates how to generate an Australia Post barcode and decode it using a custom CustomerInformationInterpretingType setting for flexible data interpretation.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for extracting information, focusing on the Australia Post symbology. Developers often need to customize decoding behavior—such as interpreting customer information differently—by adjusting settings like CustomerInformationInterpretingType. The key API classes involved are BarcodeGenerator, BarCodeReader, and related parameter objects.
// Prompt: Set AustraliaPostSettings.CustomerInformationInterpretingType to Other for custom decoding of Australia Post barcodes.
// Tags: australia post, custom decoding, png, barcodegenerator, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Australia Post barcode, saves it as PNG,
/// and then reads it back using a custom CustomerInformationInterpretingType setting.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, saves the image,
    /// and reads the barcode with custom decoding options.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory and file path
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AustraliaPostDemo");
        Directory.CreateDirectory(outputDir);
        string imagePath = Path.Combine(outputDir, "AustraliaPost.png");

        // --------------------------------------------------------------------
        // Generate an Australia Post barcode with custom encoding table
        // --------------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567"))
        {
            // Set visual appearance
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Optional: use the 'Other' encoding table for generation
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.Other;

            // Save the barcode image as PNG
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Read the barcode using custom decoding settings
        // --------------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(imagePath, DecodeType.AustraliaPost))
        {
            // Apply custom customer information interpreting type
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.Other;

            // Iterate through detected barcodes and output their details
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
            }
        }
    }
}