// Title: Custom Australia Post barcode decoding using N-Table decoder
// Description: Demonstrates how to generate an Australia Post barcode with N-Table encoding and decode it using a custom customer information decoder.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on Australia Post symbology. It showcases the use of BarcodeGenerator, BarCodeReader, and AustraliaPostSettings to customize encoding tables and provide a user-defined decoder. Developers working with postal barcode standards often need to interpret custom customer information fields, making this pattern useful for integrating bespoke decoding logic.
// Prompt: Instantiate AustraliaPostSettings and assign it to BarCodeReader.RecognitionSettings for custom Australia Post decoding.
// Tags: australia post, barcode, custom decoder, n-table, generation, recognition, aspnet, aspnetcore, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Decodes the customer information field using the N-Table mapping defined by Australia Post.
/// </summary>
class NTableDecoder : AustraliaPostCustomerInformationDecoder
{
    public string Decode(string customerInformationField)
    {
        // Mapping table for N-Table decoding
        string[] N_Table = { "00", "01", "02", "10", "11", "12", "20", "21", "22", "30" };
        var sb = new StringBuilder();

        // Process the field two characters at a time
        for (int i = 0; i < customerInformationField.Length; i += 2)
        {
            if (i + 2 <= customerInformationField.Length)
            {
                string segment = customerInformationField.Substring(i, 2);
                // Find the segment in the N-Table and append its index
                for (int j = 0; j < N_Table.Length; j++)
                {
                    if (N_Table[j] == segment)
                    {
                        sb.Append(j);
                        break;
                    }
                }
            }
        }

        return sb.ToString();
    }
}

/// <summary>
/// Generates an Australia Post barcode with N-Table encoding, reads it back using a custom decoder, and cleans up temporary files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary barcode image, decodes it with a custom N-Table decoder, and removes temporary resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AustraliaPostDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "AustraliaPost.png");

        // Generate Australia Post barcode with N-Table encoding
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "620123456701234"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Read the barcode using a custom decoder for the customer information field
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Apply custom Australia Post settings
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;
            reader.BarcodeSettings.AustraliaPost.CustomerInformationDecoder = new NTableDecoder();

            // Iterate through detected barcodes and output basic information
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                // The custom decoder processes the customer information field internally;
                // the decoded value is not directly exposed in BarCodeResult.
            }
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempDir);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }
}