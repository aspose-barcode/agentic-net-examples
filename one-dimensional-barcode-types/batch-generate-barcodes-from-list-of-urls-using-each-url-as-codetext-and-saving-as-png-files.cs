// Title: Batch generate Code128 barcodes from URLs and save as PNG files
// Description: Demonstrates how to create a barcode for each URL in a list using Aspose.BarCode, saving each image as a PNG file in a temporary folder.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat to produce barcodes in bulk. Typical scenarios include generating QR codes, product labels, or tracking identifiers from a collection of data items. Developers often need to automate barcode creation for lists of strings, URLs, or IDs, and this pattern provides a straightforward, repeatable approach.
// Prompt: Batch generate barcodes from a list of URLs, using each URL as CodeText and saving as PNG files.
// Tags: barcode symbology, generation, png, aspose.barcode, code128, batch, c#

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch generation of Code128 barcodes from a list of URLs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates barcodes for each URL and saves them as PNG files.
    /// </summary>
    static void Main()
    {
        // Define a sample list of URLs to be encoded as barcodes.
        List<string> urls = new List<string>
        {
            "https://example.com",
            "https://openai.com",
            "https://github.com",
            "https://dotnet.microsoft.com",
            "https://aspose.com"
        };

        // Create a unique temporary output folder for the generated barcode images.
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine("Output folder: " + outputFolder);

        int index = 1;
        // Iterate over each URL, generate a barcode, and save it as a PNG file.
        foreach (string url in urls)
        {
            string filePath = Path.Combine(outputFolder, $"barcode_{index}.png");
            try
            {
                // Initialize the barcode generator with Code128 symbology and the URL as the code text.
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, url))
                {
                    // Optional: set any desired parameters here (e.g., dimensions, colors).
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }
                Console.WriteLine($"Generated barcode for URL {index}: {url}");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during barcode generation.
                Console.WriteLine($"Failed to generate barcode for URL {index}: {ex.Message}");
            }
            index++;
        }

        Console.WriteLine("Barcode generation completed.");
    }
}