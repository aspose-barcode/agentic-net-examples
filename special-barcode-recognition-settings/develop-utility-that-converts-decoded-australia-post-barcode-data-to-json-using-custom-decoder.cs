// Title: Australia Post Barcode Generation, Custom Decoding, and JSON Output
// Description: Demonstrates generating an Australia Post barcode, decoding its customer information with a custom decoder, and formatting the result as JSON.
// Category-Description: Shows Aspose.BarCode barcode generation and recognition for Australia Post symbology. Uses BarcodeGenerator, BarCodeReader, and a custom AustraliaPostCustomerInformationDecoder to extract and interpret customer data, a common need for logistics and mailing applications. This example belongs to the barcode generation and custom decoding category, useful for developers integrating barcode processing into .NET solutions.
// Prompt: Develop a utility that converts decoded Australia Post barcode data to JSON using a custom decoder.
// Tags: australia post,barcode generation,barcode recognition,custom decoder,json output,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Custom decoder for Australia Post customer information fields.
/// In this simple example the decoder returns the raw field unchanged.
/// </summary>
public class MyDecoder : AustraliaPostCustomerInformationDecoder
{
    /// <summary>
    /// Decodes the supplied customer information field.
    /// </summary>
    /// <param name="customerInformationField">The raw customer information string extracted from the barcode.</param>
    /// <returns>The decoded string, or an empty string if the input is null.</returns>
    public string Decode(string customerInformationField)
    {
        // Simple example: return the field unchanged
        return customerInformationField ?? string.Empty;
    }
}

/// <summary>
/// Entry point for the Australia Post barcode demo.
/// Generates a barcode, reads it with a custom decoder, and outputs JSON.
/// </summary>
class Program
{
    /// <summary>
    /// Main method that orchestrates barcode creation, decoding, and cleanup.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // Create a temporary folder for the barcode image
        // -----------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AusPostDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string barcodePath = Path.Combine(tempFolder, "auspost.png");

        // -----------------------------------------------------------------
        // Generate an Australia Post barcode with specific parameters
        // -----------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567AB12"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // -----------------------------------------------------------------
        // Verify the barcode image file was created successfully
        // -----------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // -----------------------------------------------------------------
        // Read and decode the barcode using the custom decoder
        // -----------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Configure reader to use CTable interpretation and the custom decoder
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;
            reader.BarcodeSettings.AustraliaPost.CustomerInformationDecoder = new MyDecoder();

            // Process each detected barcode
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Full code text includes both routing and customer information
                string fullCode = result.CodeText ?? string.Empty;

                // Extract the customer information portion (characters after the first 10)
                string customerInfo = fullCode.Length > 10 ? fullCode.Substring(10) : string.Empty;

                // Decode the customer information using the custom decoder
                string decodedInfo = new MyDecoder().Decode(customerInfo);

                // Build a simple JSON representation of the result
                string json = $"{{\"CodeText\":\"{fullCode}\",\"DecodedCustomerInfo\":\"{decodedInfo}\"}}";
                Console.WriteLine(json);
            }
        }

        // -----------------------------------------------------------------
        // Clean up temporary files and directories
        // -----------------------------------------------------------------
        try
        {
            File.Delete(barcodePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}