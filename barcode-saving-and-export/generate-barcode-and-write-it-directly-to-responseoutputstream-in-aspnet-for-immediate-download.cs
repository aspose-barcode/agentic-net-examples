// Title: Generate barcode and stream to ASP.NET response for immediate download
// Description: Demonstrates creating a Code128 barcode image in memory and saving it to a temporary file; in ASP.NET the image can be sent directly to the client via Response.OutputStream.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showing how to use BarcodeGenerator with EncodeTypes, configure parameters such as XDimension, and output the result as PNG. Typical use cases include on‑the‑fly barcode creation for web applications, where developers need to deliver the image to browsers without storing it permanently. The snippet highlights key classes like BarcodeGenerator, BarCodeImageFormat, and stream handling, which are common when integrating barcode generation into ASP.NET pipelines.
// Prompt: Generate a barcode and write it directly to Response.OutputStream in ASP.NET for immediate download.
// Tags: barcode, code128, aspnet, response, outputstream, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Code128 barcode, saves it to a temporary file,
/// and illustrates how the image could be streamed directly to an ASP.NET response.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes it to a file.
    /// In a real ASP.NET scenario the MemoryStream would be written to Response.OutputStream.
    /// </summary>
    static void Main()
    {
        // The text to encode in the barcode.
        string codeText = "12345678";

        // Path to a temporary file where the generated image will be saved.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode.png");

        // Create a BarcodeGenerator for Code128 symbology with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Adjust the X-dimension (module width) of the barcode; 4 pixels per module.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Use a MemoryStream to hold the generated PNG image in memory.
            using (var ms = new MemoryStream())
            {
                // Save the barcode image to the memory stream in PNG format.
                generator.Save(ms, BarCodeImageFormat.Png);

                // Reset the stream position to the beginning before reading.
                ms.Position = 0;

                // Write the memory stream contents to a physical file for demonstration.
                using (var fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    ms.CopyTo(fileStream);
                }
            }
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode image saved to: {outputPath}");

        // In an ASP.NET environment, the MemoryStream would be written to
        // Response.OutputStream with appropriate headers for immediate download.
    }
}