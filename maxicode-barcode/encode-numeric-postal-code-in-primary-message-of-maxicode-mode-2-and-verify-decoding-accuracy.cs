// Title: Encode and Verify MaxiCode Mode 2 with Numeric Postal Code
// Description: Demonstrates generating a MaxiCode barcode in Mode 2 that encodes a numeric postal code, then decodes it to confirm data integrity.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation and recognition category. It showcases the use of ComplexBarcodeGenerator, MaxiCodeCodetextMode2, BarCodeReader, and ComplexCodetextReader to create and read MaxiCode symbols, a common requirement in shipping and logistics applications where accurate encoding of postal information is critical. Developers often need to generate Mode 2 MaxiCode barcodes for parcel tracking and verify them programmatically.
// Prompt: Encode a numeric postal code in the primary message of a MaxiCode Mode 2 and verify decoding accuracy.
// Tags: maxicode, mode2, encoding, decoding, barcode-generation, barcode-recognition, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates encoding a numeric postal code into a MaxiCode Mode 2 barcode and verifying the decoded values.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, reads it back, and validates the decoded fields.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "MaxiCodeMode2.png");

        // Create MaxiCode codetext for Mode 2 with a numeric postal code and other required fields.
        var maxiCodeCodetext = new MaxiCodeCodetextMode2
        {
            PostalCode = "123456789", // 9‑digit numeric postal code
            CountryCode = 56,
            ServiceCategory = 999
        };

        // Create a standard (unstructured) second message and assign it to the codetext.
        var secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = "Test second message"
        };
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate the MaxiCode barcode using ComplexBarcodeGenerator.
        using (var generator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            // Set the barcode mode to Mode 2.
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;

            // Optional: adjust the module size (pixel dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the generated barcode image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(outputPath))
        {
            Console.WriteLine("Failed to generate barcode image.");
            return;
        }

        // Read and decode the barcode from the saved image.
        using (var reader = new BarCodeReader(outputPath, DecodeType.MaxiCode))
        {
            var results = reader.ReadBarCodes();

            // Ensure at least one barcode was detected.
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode (typically only one for this example).
            foreach (var result in results)
            {
                // Decode complex codetext from the result using the appropriate mode.
                var decodedCodetext = ComplexCodetextReader.TryDecodeMaxiCode(result.Extended.MaxiCode.Mode, result.CodeText);
                var decodedMode2 = decodedCodetext as MaxiCodeCodetextMode2;

                // Verify that the decoded codetext is indeed Mode 2.
                if (decodedMode2 == null)
                {
                    Console.WriteLine("Decoded codetext is not Mode 2.");
                    continue;
                }

                // Compare each field with the original values.
                bool postalMatch = decodedMode2.PostalCode == maxiCodeCodetext.PostalCode;
                bool countryMatch = decodedMode2.CountryCode == maxiCodeCodetext.CountryCode;
                bool serviceMatch = decodedMode2.ServiceCategory == maxiCodeCodetext.ServiceCategory;
                bool secondMessageMatch = (decodedMode2.SecondMessage as MaxiCodeStandardSecondMessage)?.Message == secondMessage.Message;

                // Output verification result.
                if (postalMatch && countryMatch && serviceMatch && secondMessageMatch)
                {
                    Console.WriteLine("Decoding successful: all fields match.");
                }
                else
                {
                    Console.WriteLine("Decoding mismatch:");
                    Console.WriteLine($"PostalCode: expected {maxiCodeCodetext.PostalCode}, got {decodedMode2.PostalCode}");
                    Console.WriteLine($"CountryCode: expected {maxiCodeCodetext.CountryCode}, got {decodedMode2.CountryCode}");
                    Console.WriteLine($"ServiceCategory: expected {maxiCodeCodetext.ServiceCategory}, got {decodedMode2.ServiceCategory}");
                    Console.WriteLine($"SecondMessage: expected {secondMessage.Message}, got {(decodedMode2.SecondMessage as MaxiCodeStandardSecondMessage)?.Message}");
                }
            }
        }

        // Clean up the generated barcode image file.
        try
        {
            File.Delete(outputPath);
        }
        catch
        {
            // Ignore any cleanup errors.
        }
    }
}