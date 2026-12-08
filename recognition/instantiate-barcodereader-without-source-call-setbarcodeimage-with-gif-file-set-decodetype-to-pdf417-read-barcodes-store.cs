// Title: Read PDF417 barcodes from a GIF image and save results to a text file
// Description: Demonstrates how to instantiate BarCodeReader without an initial image, load a GIF file, restrict decoding to PDF417 symbology, and write detected barcode texts to a file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader, SetBarCodeImage, and SetBarCodeReadType for selective symbology decoding. Typical scenarios include batch processing of images to extract specific barcode types such as PDF417 for inventory, shipping, or document scanning applications. Developers often need to read barcodes from various image formats and export the results for further processing.
// Prompt: Instantiate BarCodeReader without source, call SetBarCodeImage with GIF file, set DecodeType to PDF417, read barcodes, store text file.
// Tags: pdf417, barcode recognition, aspnet, aspose.barcode, gif, text output, barcode reader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Program demonstrating PDF417 barcode reading from a GIF image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Loads the image, configures the reader, extracts barcodes, and writes them to a text file.
    /// </summary>
    static void Main()
    {
        // Path to the GIF image containing the barcode
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "sample.gif");
        // Path to the output text file where barcode texts will be saved
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Barcodes.txt");

        // Verify that the source image exists before proceeding
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Remove any previous output file to start with a clean slate
        if (File.Exists(outputPath))
        {
            File.Delete(outputPath);
        }

        // Create a BarCodeReader instance without an initial image source
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Load the GIF image into the reader
            reader.SetBarCodeImage(imagePath);
            // Restrict decoding to PDF417 symbology only
            reader.SetBarCodeReadType(DecodeType.Pdf417);

            // Perform the barcode detection
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each detected barcode's text to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine(result.CodeText);
                }
            }

            // Inform the user of the operation outcome
            Console.WriteLine($"Detected {results.Length} barcode(s). Results saved to: {outputPath}");
        }
    }
}