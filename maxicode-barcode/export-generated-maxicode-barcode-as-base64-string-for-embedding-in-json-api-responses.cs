// Title: Export MaxiCode barcode as Base64 string
// Description: Demonstrates generating a MaxiCode barcode with Aspose.BarCode, converting it to PNG, and encoding the image to a Base64 string for use in JSON APIs.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on image output and data encoding. It shows how to use BarcodeGenerator with EncodeTypes.MaxiCode, configure barcode parameters, save the image to a stream, and convert the binary data to Base64. Developers creating web services or APIs often need to embed barcode images directly in JSON responses without writing files to disk.
// Prompt: Export a generated MaxiCode barcode as a base64 string for embedding in JSON API responses.
// Tags: maxicode, barcode generation, base64, json, aspnet, aspose.barcode, image encoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

namespace MaxiCodeBase64Example
{
    /// <summary>
    /// Provides an example of generating a MaxiCode barcode and returning it as a Base64 string.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point. Generates a MaxiCode barcode for sample text and writes the Base64 string to console.
        /// </summary>
        static void Main()
        {
            // Sample text to encode in the MaxiCode barcode
            string codeText = "Sample MaxiCode";

            // Generate the Base64 representation of the barcode image
            string base64 = GenerateMaxiCodeBase64(codeText);

            // Output the Base64 string (e.g., to be used in a JSON payload)
            Console.WriteLine(base64);
        }

        /// <summary>
        /// Generates a MaxiCode barcode, saves it as PNG into a memory stream, and returns the image as a Base64 string.
        /// </summary>
        /// <param name="codeText">The text to encode in the barcode.</param>
        /// <returns>Base64-encoded PNG image of the generated barcode.</returns>
        static string GenerateMaxiCodeBase64(string codeText)
        {
            // Use a memory stream to avoid writing to disk
            using (var ms = new MemoryStream())
            {
                // Initialize the barcode generator for MaxiCode symbology
                using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
                {
                    // Set the X-dimension (module size) in pixels
                    generator.Parameters.Barcode.XDimension.Pixels = 15f;

                    // Save the barcode image as PNG into the memory stream
                    generator.Save(ms, BarCodeImageFormat.Png);
                }

                // Convert the stream contents to a byte array
                byte[] imageBytes = ms.ToArray();

                // Encode the byte array to a Base64 string
                return Convert.ToBase64String(imageBytes);
            }
        }
    }
}