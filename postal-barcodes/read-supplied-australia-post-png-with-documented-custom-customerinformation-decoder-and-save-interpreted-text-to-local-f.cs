// Title: Decode Australia Post barcode using custom customer-information decoder
// Description: Demonstrates reading an Australia Post PNG barcode, applying a custom customer‑information decoder, and writing the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on custom decoding of Australia Post barcodes. It showcases the use of BarCodeReader, DecodeType.AustraliaPost, and the AustraliaPostCustomerInformationDecoder class to interpret customer information fields. Developers working with postal services often need to extract and process encoded address data, making custom decoders essential for handling proprietary formats.
// Prompt: Read a supplied Australia Post PNG with the documented custom customer-information decoder and save the interpreted text to a local file.
// Tags: australia post, barcode, decoding, custom decoder, file output, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Custom decoder for Australia Post customer information field.
/// </summary>
class MyDecoder : AustraliaPostCustomerInformationDecoder
{
    public string Decode(string customerInformationField)
    {
        // Simple decoder that returns the raw customer information field unchanged
        return customerInformationField;
    }
}

/// <summary>
/// Demonstrates reading an Australia Post barcode, applying a custom decoder,
/// and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Paths for input image and output text file
        string inputImagePath = "AustraliaPost.png";
        string outputTextPath = "DecodedText.txt";

        // Verify that the input image exists
        if (!File.Exists(inputImagePath))
        {
            Console.WriteLine($"Input file not found: {inputImagePath}");
            return;
        }

        try
        {
            // Initialize the barcode reader for Australia Post format
            using (BarCodeReader reader = new BarCodeReader(inputImagePath, DecodeType.AustraliaPost))
            {
                // Assign the custom customer information decoder
                reader.BarcodeSettings.AustraliaPost.CustomerInformationDecoder = new MyDecoder();

                bool decoded = false;

                // Iterate through detected barcodes (process only the first one)
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    // Write the full CodeText (includes FCC, DPID, and decoded customer info) to the output file
                    File.WriteAllText(outputTextPath, result.CodeText ?? string.Empty);
                    decoded = true;
                    break;
                }

                // Inform the user about the outcome
                if (!decoded)
                {
                    Console.WriteLine("No barcode detected in the image.");
                }
                else
                {
                    Console.WriteLine($"Decoded text saved to: {outputTextPath}");
                }
            }
        }
        catch (Exception ex)
        {
            // Handle any errors that occur during processing
            Console.WriteLine($"Error during barcode processing: {ex.Message}");
        }
    }
}