// Title: Decode Dutch KIX barcode from a byte array
// Description: Demonstrates generating a Dutch KIX barcode, storing it in memory, and decoding it directly from a byte array while handling format exceptions.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, focusing on the Dutch KIX symbology. Developers often need to work with in‑memory images for web services, APIs, or automated testing, and this snippet illustrates typical API classes and error handling patterns.
// Prompt: Decode a Dutch KIX barcode from a byte array and handle potential format exceptions.
// Tags: dutch kix, barcode, decode, byte array, aspose.barcode, generation, recognition, exception handling

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates generating and decoding a Dutch KIX barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Dutch KIX barcode, converts it to a byte array, and decodes it while handling possible exceptions.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the Dutch KIX barcode.
        const string codeText = "123456ASPOSE";

        // Generate the barcode image and store it in a byte array.
        byte[] barcodeBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.DutchKIX, codeText))
        {
            // Configure barcode appearance.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.BarHeight.Pixels = 50;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                barcodeBytes = ms.ToArray();
            }
        }

        // Attempt to decode the barcode from the in‑memory byte array.
        try
        {
            using (var inputStream = new MemoryStream(barcodeBytes))
            using (var reader = new BarCodeReader(inputStream, DecodeType.DutchKIX))
            {
                bool anyFound = false;

                // Iterate through all detected barcodes.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    anyFound = true;
                    Console.WriteLine($"CodeText: {result.CodeText}");
                    Console.WriteLine($"CodeType: {result.CodeType}");
                    Console.WriteLine($"CodeTypeName: {result.CodeTypeName}");
                }

                // Inform the user if no barcode was detected.
                if (!anyFound)
                {
                    Console.WriteLine("No barcode detected in the provided data.");
                }
            }
        }
        // Handle specific barcode format exceptions.
        catch (BarCodeException ex)
        {
            Console.WriteLine($"BarCodeException: {ex.Message}");
        }
        // Handle any other unexpected errors.
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }
}