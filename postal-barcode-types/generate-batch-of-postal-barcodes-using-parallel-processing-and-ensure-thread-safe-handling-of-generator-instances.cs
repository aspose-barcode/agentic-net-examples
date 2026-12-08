// Title: Parallel Generation of Postal Barcodes with Thread‑Safe Instances
// Description: Demonstrates how to generate a batch of postal barcodes in parallel while ensuring each thread uses its own BarcodeGenerator instance.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing parallel processing for high‑throughput barcode creation. It highlights the use of BarcodeGenerator, EncodeTypes, and image saving options, which are common tasks for developers building bulk barcode workflows such as mailing, inventory, or logistics systems.
// Prompt: Generate a batch of postal barcodes using parallel processing and ensure thread‑safe handling of generator instances.
// Tags: barcode symbology, generation, png, parallel, thread-safe, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point for generating multiple postal barcodes in parallel.
/// </summary>
class Program
{
    /// <summary>
    /// Creates a temporary output folder, defines barcode tasks, and generates each barcode concurrently.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the batch output
        string outputFolder = Path.Combine(Path.GetTempPath(), "PostalBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Prepare a list of barcode generation tasks
        var tasks = new List<BarcodeTask>
        {
            new BarcodeTask(EncodeTypes.Planet, "123456", "Planet_123456.png"),
            new BarcodeTask(EncodeTypes.Planet, "987654321", "Planet_987654321.png"),
            new BarcodeTask(EncodeTypes.Postnet, "1159628792", "Postnet_1159628792.png"),
            new BarcodeTask(EncodeTypes.RM4SCC, "AB12CD34", "RM4SCC_AB12CD34.png"),
            new BarcodeTask(EncodeTypes.RM4SCC, "XYZ7890", "RM4SCC_XYZ7890.png")
        };

        // Generate barcodes in parallel; each iteration uses its own generator instance
        Parallel.ForEach(tasks, task =>
        {
            try
            {
                // Instantiate a generator for the specific encode type and code text
                using (var generator = new BarcodeGenerator(task.EncodeType, task.CodeText))
                {
                    // Apply common settings for postal barcodes
                    generator.Parameters.Barcode.XDimension.Pixels = 4;
                    generator.Parameters.Barcode.Postal.ShortBarHeight.Pixels = 20;

                    // Build the full output path and save the barcode as PNG
                    string outputPath = Path.Combine(outputFolder, task.FileName);
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during generation
                Console.WriteLine($"Error generating {task.FileName}: {ex.Message}");
            }
        });

        Console.WriteLine("Batch generation completed.");
    }

    // Simple data holder for each barcode generation request
    private class BarcodeTask
    {
        public BaseEncodeType EncodeType { get; }
        public string CodeText { get; }
        public string FileName { get; }

        public BarcodeTask(BaseEncodeType encodeType, string codeText, string fileName)
        {
            EncodeType = encodeType;
            CodeText = codeText;
            FileName = fileName;
        }
    }
}