// Title: Parallel Barcode Generation Using TPL
// Description: Demonstrates generating multiple Code128 barcodes in parallel with the Aspose.BarCode library to speed up processing of large data sets.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator, EncodeTypes, and BarCodeImageFormat for batch barcode creation. Typical use cases include producing thousands of barcodes for inventory, shipping, or ticketing systems where performance matters. Developers often need to parallelize I/O‑bound generation to fully utilize CPU cores.
// Prompt: Parallelize barcode generation for large datasets using Task Parallel Library to improve performance.
// Tags: barcode symbology, generation, parallel, tpls, png, aspose.barcode, code128

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Sample program that generates a set of Code128 barcodes in parallel using the Task Parallel Library (TPL).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates a temporary output folder, builds a sample data set,
    /// and generates barcode images concurrently.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for barcode images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine($"Output folder: {outputFolder}");

        // Build a sample dataset (replace with real data as needed)
        List<string> data = new List<string>();
        for (int i = 1; i <= 8; i++)
        {
            data.Add($"Item{i:D3}");
        }

        // Configure parallel execution options (use all available processors)
        ParallelOptions options = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };

        // Generate barcodes in parallel
        Parallel.ForEach(data, options, item =>
        {
            try
            {
                // Determine the file path for the current barcode image
                string filePath = Path.Combine(outputFolder, $"{item}.png");

                // Create a barcode generator for Code128 with the current item as the value
                using (var generator = new BarcodeGenerator(EncodeTypes.Code128, item))
                {
                    // Optional: set a simple parameter (e.g., X-dimension) to control barcode size
                    generator.Parameters.Barcode.XDimension.Point = 2f;

                    // Save the generated barcode as a PNG file
                    generator.Save(filePath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Generated: {filePath}");
            }
            catch (Exception ex)
            {
                // Log any errors that occur during barcode generation for the current item
                Console.WriteLine($"Error generating barcode for '{item}': {ex.Message}");
            }
        });

        Console.WriteLine("Barcode generation completed.");
    }
}