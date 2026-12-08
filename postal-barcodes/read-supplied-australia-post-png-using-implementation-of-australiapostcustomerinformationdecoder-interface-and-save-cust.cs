// Title: Decode Australia Post barcode customer information with a custom decoder
// Description: Demonstrates reading an Australia Post PNG barcode, applying a custom customer information decoder, and saving the decoded text to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, focusing on the Australia Post symbology. It showcases the use of BarCodeReader, DecodeType.AustraliaPost, and the AustraliaPostCustomerInformationDecoder interface to customize how customer information fields are interpreted. Developers often need to extract and process specific data from Australia Post barcodes, such as customer details, for logistics and mailing applications.
// Prompt: Read a supplied Australia Post PNG using an implementation of the AustraliaPostCustomerInformationDecoder interface and save the custom decoded customer text.
// Tags: barcode, australia post, decoding, custom decoder, file output, aspose.barcode, csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Custom implementation of the AustraliaPostCustomerInformationDecoder interface.
/// Replace the Decode method logic with actual decoding rules as required.
/// </summary>
class CustomCustomerInfoDecoder : AustraliaPostCustomerInformationDecoder
{
    /// <summary>
    /// Decodes the raw customer information field extracted from the barcode.
    /// </summary>
    /// <param name="customerInformationField">The raw customer information string.</param>
    /// <returns>The decoded customer information.</returns>
    public string Decode(string customerInformationField)
    {
        // Example custom decoding: simply return the field unchanged.
        // Replace with actual decoding logic as needed.
        return customerInformationField;
    }
}

/// <summary>
/// Entry point for the example that reads an Australia Post barcode,
/// applies a custom decoder, and writes the decoded information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Main method that orchestrates barcode reading, decoding, and file output.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument can specify the input PNG path.</param>
    static void Main(string[] args)
    {
        // Determine input file path (use argument if provided, otherwise default).
        string inputPath = args.Length > 0 ? args[0] : "AustraliaPost.png";
        string outputPath = "DecodedCustomerInfo.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Instantiate the custom decoder that implements AustraliaPostCustomerInformationDecoder.
        var decoder = new CustomCustomerInfoDecoder();

        // Create a BarCodeReader for the Australia Post symbology.
        using (var reader = new BarCodeReader(inputPath, DecodeType.AustraliaPost))
        {
            // Configure barcode settings: set interpreting type (required for the API) and assign the custom decoder.
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.NTable;
            reader.BarcodeSettings.AustraliaPost.CustomerInformationDecoder = decoder;

            var sb = new StringBuilder();

            // Iterate through all detected barcodes in the image.
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                // Full text of the barcode; may be null, so default to empty string.
                string fullCodeText = result.CodeText ?? string.Empty;

                // Extract the customer information field (characters after the first 10).
                string customerInfo = fullCodeText.Length > 10 ? fullCodeText.Substring(10) : string.Empty;

                // Decode the extracted customer information using the custom decoder.
                string decodedCustomerInfo = decoder.Decode(customerInfo);

                // Append details to the output buffer.
                sb.AppendLine($"Full CodeText: {fullCodeText}");
                sb.AppendLine($"Customer Info Field: {customerInfo}");
                sb.AppendLine($"Decoded Customer Info: {decodedCustomerInfo}");
                sb.AppendLine();
            }

            // Write the accumulated results to the output text file.
            try
            {
                File.WriteAllText(outputPath, sb.ToString());
                Console.WriteLine($"Decoded customer information saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to write output file: {ex.Message}");
            }
        }
    }
}