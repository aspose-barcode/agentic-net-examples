// Title: Generate Code128 Barcode and Output as Base64 PNG
// Description: Demonstrates generating a Code128 barcode using Aspose.BarCode, saving it as PNG, converting to Base64, and printing the string.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes to create barcodes, save them in various image formats, and handle the output stream. Typical use cases include creating barcode images for web applications, embedding them in HTML or returning them from ASP.NET MVC actions. Developers often need to generate barcodes on the fly and return them as FileResult or Base64 strings for client-side rendering.
// Prompt: Integrate barcode generation into an ASP.NET MVC controller and return the image as a FileResult.
// Tags: code128, barcode generation, png, base64, aspose.barcode, asp.net mvc, filereturn

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, saves it as PNG,
/// converts the image to a Base64 string, and writes the result to the console.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and outputs its Base64 representation.
    /// </summary>
    static void Main()
    {
        // Define the text to encode in the barcode.
        string codeText = "12345678";

        // Create a BarcodeGenerator for Code128 symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Use a memory stream to hold the generated PNG image.
            using (var ms = new MemoryStream())
            {
                // Save the barcode image to the memory stream in PNG format.
                generator.Save(ms, BarCodeImageFormat.Png);

                // Reset the stream position to the beginning before reading.
                ms.Position = 0;

                // Convert the PNG byte array to a Base64 string.
                string base64 = Convert.ToBase64String(ms.ToArray());

                // Output the Base64 string to the console.
                Console.WriteLine("Barcode PNG Base64:");
                Console.WriteLine(base64);
            }
        }
    }
}