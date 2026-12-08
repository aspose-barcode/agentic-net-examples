// Title: Generate QR HIBC LIC Barcode with ComplexBarcodeGenerator and Output to Stream
// Description: Demonstrates how to create a HIBC LIC QR barcode using Aspose.BarCode's ComplexBarcodeGenerator and write the resulting PNG image to a memory stream (representative of an HTTP response).
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It shows how to work with the ComplexBarcodeGenerator, HIBCLICSecondaryAndAdditionalDataCodetext, and related data classes to produce HIBC‑LIC QR codes. Typical use cases include pharmaceutical labeling, where secondary and additional product information must be encoded in a QR barcode. Developers often need to configure barcode parameters, generate the image, and stream it directly to a client response.
// Prompt: Use ComplexBarcodeGenerator to produce a QR HIBC LIC barcode and write the image directly to an HTTP response stream.
// Tags: barcode, hibc, lic, qr, complexbarcode, aspnet, png, stream, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing.Imaging;

/// <summary>
/// Entry point for the QR HIBC LIC barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a HIBC LIC QR barcode and writes the PNG image to a memory stream.
    /// </summary>
    static void Main()
    {
        // In a real web application the generated image would be written directly to the HTTP response stream.
        // This console example demonstrates the core barcode generation logic and writes the image to a MemoryStream.

        // Create secondary and additional data required for a HIBC LIC QR barcode.
        var secondaryData = new SecondaryAndAdditionalData
        {
            ExpiryDate = DateTime.Now,
            ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
            Quantity = 30,
            LotNumber = "LOT123",
            SerialNumber = "SERIAL123",
            DateOfManufacture = DateTime.Now
        };

        // Assemble the complex code text that includes the barcode type, data, and link character.
        var complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCQRLIC,
            Data = secondaryData,
            LinkCharacter = '+'
        };

        // Generate the barcode and save it to a memory stream (simulating an HTTP response).
        using (var memoryStream = new MemoryStream())
        {
            using (var generator = new ComplexBarcodeGenerator(complexCodetext))
            {
                // Adjust the X-dimension (module size) of the barcode in pixels.
                generator.Parameters.Barcode.XDimension.Pixels = 10;

                // Save the generated barcode as a PNG image into the memory stream.
                generator.Save(memoryStream, BarCodeImageFormat.Png);
            }

            // Output information about the generated image size.
            Console.WriteLine($"HIBC LIC QR barcode generated. Image size: {memoryStream.Length} bytes.");
        }
    }
}