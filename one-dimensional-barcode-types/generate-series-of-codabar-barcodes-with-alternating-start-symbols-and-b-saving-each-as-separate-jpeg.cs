// Title: Generate multiple Codabar barcodes with alternating start symbols
// Description: Demonstrates how to create a series of Codabar barcodes, alternating the start/stop symbol between A and B, and save each barcode as an individual JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.Codabar. It shows how to configure Codabar-specific parameters such as start/stop symbols, adjust visual settings, and export images. Developers working with inventory, shipping, or point‑of‑sale systems often need to generate Codabar barcodes programmatically for labeling and scanning purposes.
// Prompt: Generate a series of Codabar barcodes with alternating start symbols A and B, saving each as a separate JPEG.
// Tags: codabar, barcode generation, jpeg output, startstop symbols, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating multiple Codabar barcodes with alternating start symbols and saving them as JPEG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, generates a set of Codabar barcodes, and writes each to a JPEG file.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "CodabarOutput");
        Directory.CreateDirectory(outputDir);

        // Number of barcodes to generate
        int count = 6;

        // Sample data (without start/stop characters) to encode
        string data = "123456";

        // Loop to generate each barcode with alternating start symbols
        for (int i = 0; i < count; i++)
        {
            // Choose start/stop symbol: A for even indexes, B for odd indexes
            CodabarSymbol startSymbol = (i % 2 == 0) ? CodabarSymbol.A : CodabarSymbol.B;
            CodabarSymbol stopSymbol = startSymbol; // Use the same symbol for stop

            // Build a unique file name for each barcode image
            string fileName = $"Codabar_{startSymbol}_{i + 1}.jpg";
            string filePath = Path.Combine(outputDir, fileName);

            try
            {
                // Initialize the barcode generator with Codabar symbology and data
                using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, data))
                {
                    // Optional visual setting: set the X-dimension (module width) in pixels
                    generator.Parameters.Barcode.XDimension.Pixels = 2f;

                    // Apply the selected start and stop symbols
                    generator.Parameters.Barcode.Codabar.StartSymbol = startSymbol;
                    generator.Parameters.Barcode.Codabar.StopSymbol = stopSymbol;

                    // Save the generated barcode as a JPEG image
                    generator.Save(filePath, BarCodeImageFormat.Jpeg);
                }

                Console.WriteLine($"Saved barcode to: {filePath}");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during generation or saving
                Console.WriteLine($"Failed to generate barcode {i + 1}: {ex.Message}");
            }
        }
    }
}