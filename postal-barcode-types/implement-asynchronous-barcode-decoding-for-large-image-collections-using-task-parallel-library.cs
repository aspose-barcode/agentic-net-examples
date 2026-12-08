// Title: Asynchronous barcode decoding for large image collections
// Description: This example generates several barcode images and then decodes them concurrently using Aspose.BarCode's multithreaded processor settings.
// Category-Description: Shows how to use Aspose.BarCode generation and recognition APIs together with the Task Parallel Library to efficiently process many images. It covers BarcodeGenerator, BarCodeReader, processor settings, and high‑performance quality settings—common tasks for developers handling bulk barcode scanning in batch jobs or server‑side services.
// Prompt: Implement asynchronous barcode decoding for large image collections using Task Parallel Library.
// Tags: barcode, generation, recognition, async, tpl, png, code128, qr, datamatrix, pdf417, aztec

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates asynchronous decoding of a collection of barcode images using Aspose.BarCode and TPL.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, decodes them in parallel, and cleans up temporary files.
    /// </summary>
    static void Main(string[] args)
    {
        // Create a dedicated temporary folder for sample barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define sample barcodes to generate (type, text, file name)
        var samples = new List<(BaseEncodeType encode, string text, string fileName)>
        {
            (EncodeTypes.Code128, "ABC123", "code128.png"),
            (EncodeTypes.QR, "https://example.com", "qr.png"),
            (EncodeTypes.DataMatrix, "DM12345", "datamatrix.png"),
            (EncodeTypes.Pdf417, "PDF417DATA", "pdf417.png"),
            (EncodeTypes.Aztec, "AztecData", "aztec.png")
        };

        var filePaths = new List<string>();

        // Generate barcode images and collect their file paths
        foreach (var (encode, text, fileName) in samples)
        {
            string path = Path.Combine(tempFolder, fileName);
            using (var generator = new BarcodeGenerator(encode, text))
            {
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Save(path, BarCodeImageFormat.Png);
            }
            filePaths.Add(path);
        }

        // Configure multithreading for barcode reading (use all CPU cores)
        BarCodeReader.ProcessorSettings.UseAllCores = true;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = Environment.ProcessorCount;

        // Asynchronously decode each barcode image using TPL
        var decodeTasks = new List<Task>();
        foreach (var file in filePaths)
        {
            var task = Task.Run(() =>
            {
                if (!File.Exists(file))
                {
                    Console.WriteLine($"File not found: {file}");
                    return;
                }

                try
                {
                    using (var reader = new BarCodeReader(file, DecodeType.AllSupportedTypes))
                    {
                        // Use high‑performance quality settings for faster processing
                        reader.QualitySettings = QualitySettings.HighPerformance;
                        var results = reader.ReadBarCodes();

                        // Output each decoded result
                        foreach (var result in results)
                        {
                            Console.WriteLine($"File: {Path.GetFileName(file)} - Type: {result.CodeTypeName}, Text: {result.CodeText}");
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Failed to read {file}: {ex.Message}");
                }
            });
            decodeTasks.Add(task);
        }

        // Wait for all decoding tasks to complete
        Task.WaitAll(decodeTasks.ToArray());

        // Clean up generated files
        foreach (var file in filePaths)
        {
            try { File.Delete(file); } catch { }
        }

        // Remove the temporary folder
        try { Directory.Delete(tempFolder, true); } catch { }

        Console.WriteLine("Processing completed.");
    }
}