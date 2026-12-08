// Title: Verify custom CustomerInformationDecoder receives raw barcode bytes
// Description: Demonstrates generating an Australia Post barcode, reading it with a custom decoder, and confirming the decoder receives the raw customer information field.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on custom decoding of Australia Post customer information. It showcases the use of BarcodeGenerator, BarCodeReader, and AustraliaPostCustomerInformationDecoder to handle raw barcode data, a common requirement for developers needing fine‑grained control over barcode interpretation.
// Prompt: Write a unit test verifying custom CustomerInformationDecoder receives raw barcode bytes before interpretation.
// Tags: australia post, decoding, custom decoder, png, barcodegenerator, barcodereader, australiaPostCustomerInformationDecoder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Custom decoder that captures the raw customer information field for verification.
/// </summary>
class MyDecoder : AustraliaPostCustomerInformationDecoder
{
    /// <summary>
    /// Gets the captured customer information field after decoding.
    /// </summary>
    public string Captured { get; private set; }

    /// <summary>
    /// Captures the provided customer information field and returns it unchanged.
    /// </summary>
    /// <param name="customerInformationField">The raw customer information field extracted from the barcode.</param>
    /// <returns>The same field that was passed in.</returns>
    public string Decode(string customerInformationField)
    {
        Captured = customerInformationField;
        // Return the raw field unchanged for this test
        return customerInformationField;
    }
}

/// <summary>
/// Demonstrates generating and reading an Australia Post barcode with a custom decoder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it using a custom decoder, and validates the captured data.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for test artifacts
        string tempFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "barcode.png");

        // Generate an Australia Post barcode with NTable customer info ("00")
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "591234567800"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.NTable;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("FAILED: Barcode image was not created.");
            return;
        }

        // Set up the custom decoder instance
        var decoder = new MyDecoder();

        // Read the barcode using BarCodeReader
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Change interpreting type to prove decoder receives raw data
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;
            reader.BarcodeSettings.AustraliaPost.CustomerInformationDecoder = decoder;

            // Iterate through detected barcodes (should be only one)
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"Read CodeText: {result.CodeText}");
            }
        }

        // Verify that the decoder captured the expected raw customer information field ("00")
        if (decoder.Captured == "00")
        {
            Console.WriteLine("PASSED: Decoder received raw customer information field.");
        }
        else
        {
            Console.WriteLine($"FAILED: Decoder captured '{decoder.Captured ?? "null"}' instead of expected '00'.");
        }

        // Clean up temporary files and folder
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup not critical for test outcome
        }
    }
}