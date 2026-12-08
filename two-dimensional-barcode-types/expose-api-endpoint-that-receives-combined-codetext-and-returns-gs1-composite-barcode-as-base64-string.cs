// Title: Generate GS1 Composite barcode and return as Base64 string
// Description: Demonstrates creating a GS1 Composite barcode from a combined linear and 2D CodeText, encoding it to PNG, and converting the image to a Base64 string for API responses.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on composite symbologies such as GS1 Composite. It showcases the use of BarcodeGenerator, EncodeTypes, and TwoDComponentType to configure both 1D and 2D components. Developers building web services or APIs often need to generate barcodes on‑the‑fly and return them in a transport‑friendly format like Base64.
// Prompt: Expose an API endpoint that receives combined CodeText and returns a GS1 Composite barcode as base64 string.
// Tags: gs1 composite, barcode generation, base64, aspose.barcode, png, encode types, web api

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a GS1 Composite barcode and outputting it as a Base64‑encoded PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, encodes it to Base64, and writes the result to the console.
    /// </summary>
    static void Main()
    {
        // Define the linear (1D) component – a valid GTIN‑14 wrapped in GS1 Application Identifier (01)
        string linearPart = "(01)01234567890128";

        // Define the 2D component – arbitrary data for the PDF417 part
        string twoDPart = "HelloWorld";

        // Combine the two components using the '|' separator required by GS1 Composite
        string combinedCodeText = $"{linearPart}|{twoDPart}";

        // Initialize the barcode generator for GS1 Composite with the combined CodeText
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, combinedCodeText))
        {
            // Set the 1D component type to GS1‑Code128
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Set the 2D component type to full PDF417 (CC_C)
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

            // Example PDF417 configuration – number of columns
            generator.Parameters.Barcode.Pdf417.Columns = 30;

            // Allow non‑GS1 data in the 2D component (required for the sample text)
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Render the barcode to a memory stream in PNG format
            using (MemoryStream ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                ms.Position = 0;

                // Convert the PNG bytes to a Base64 string
                string base64 = Convert.ToBase64String(ms.ToArray());

                // Output the Base64 string (in a real API this would be the response body)
                Console.WriteLine(base64);
            }
        }

        // Note: In a production web service, the Base64 string would be returned from an API endpoint rather than written to the console.
    }
}