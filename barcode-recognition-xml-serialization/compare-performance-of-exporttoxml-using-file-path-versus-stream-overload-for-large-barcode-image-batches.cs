// Title: Performance Comparison of ExportToXml: File Path vs Stream Overload
// Description: Demonstrates how to measure the execution time of Aspose.BarCode's ExportToXml method when saving to a file path versus writing to a memory stream for a batch of barcode images.
// Category-Description: This example belongs to the Aspose.BarCode export operations category, illustrating the use of BarcodeGenerator.ExportToXml with both file‑based and stream‑based overloads. It shows typical scenarios such as bulk barcode processing, performance benchmarking, and XML serialization of barcode metadata. Developers working with barcode generation and data exchange often need to choose the most efficient export method for large image batches.
// Prompt: Compare performance of ExportToXml using file path versus stream overload for large barcode image batches.
// Tags: barcode, export, xml, performance, file, stream, aspose.barcode, code128, serialization

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates performance measurement of ExportToXml using file path and stream overloads for a batch of barcode images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcode images, exports their XML representations using two different overloads, and prints timing results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for barcode images
        string baseFolder = Path.Combine(Path.GetTempPath(), "BarcodeBatch_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseFolder);

        // Generate a small batch of barcode images
        List<string> imagePaths = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string imagePath = Path.Combine(baseFolder, $"barcode_{i}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"Sample{i}"))
            {
                // Save barcode image as PNG
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
            imagePaths.Add(imagePath);
        }

        // Prepare folders for XML outputs (one for file‑based, one for stream‑based)
        string xmlFileFolder = Path.Combine(baseFolder, "XmlFile");
        string xmlStreamFolder = Path.Combine(baseFolder, "XmlStream");
        Directory.CreateDirectory(xmlFileFolder);
        Directory.CreateDirectory(xmlStreamFolder);

        // Measure ExportToXml using the file path overload
        Stopwatch swFile = new Stopwatch();
        swFile.Start();
        foreach (string imgPath in imagePaths)
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, Path.GetFileNameWithoutExtension(imgPath)))
            {
                // Export to XML file
                string xmlPath = Path.Combine(xmlFileFolder, Path.GetFileNameWithoutExtension(imgPath) + ".xml");
                generator.ExportToXml(xmlPath);
            }
        }
        swFile.Stop();

        // Measure ExportToXml using the stream overload
        Stopwatch swStream = new Stopwatch();
        swStream.Start();
        foreach (string imgPath in imagePaths)
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, Path.GetFileNameWithoutExtension(imgPath)))
            {
                using (var ms = new MemoryStream())
                {
                    // Export to XML stream
                    generator.ExportToXml(ms);

                    // Write the stream content to a file for verification
                    string xmlPath = Path.Combine(xmlStreamFolder, Path.GetFileNameWithoutExtension(imgPath) + ".xml");
                    using (var fileStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                    {
                        ms.Position = 0;
                        ms.CopyTo(fileStream);
                    }
                }
            }
        }
        swStream.Stop();

        // Output the timing results
        Console.WriteLine($"ExportToXml (file path) total time: {swFile.ElapsedMilliseconds} ms");
        Console.WriteLine($"ExportToXml (stream) total time: {swStream.ElapsedMilliseconds} ms");
    }
}