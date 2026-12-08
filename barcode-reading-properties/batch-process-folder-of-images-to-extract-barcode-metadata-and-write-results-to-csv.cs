// Title: Batch barcode image processing and CSV export
// Description: Demonstrates generating sample barcode images, reading them, extracting metadata, and writing the results to a CSV file.
// Category-Description: This example belongs to the Aspose.BarCode batch processing category, showcasing how to use the BarcodeGenerator for image creation and BarCodeReader for recognition. Typical use cases include bulk scanning of documents, inventory management, and automated data extraction where developers need to process multiple images, retrieve barcode details, and store them in a structured format such as CSV.
// Prompt: Batch process a folder of images to extract barcode metadata and write results to CSV.
// Tags: barcode symbology, batch processing, csv output, generation, recognition, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Contains the entry point for the batch barcode processing example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates sample barcode images, reads them, extracts metadata, and writes results to a CSV file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for sample barcode images
        string tempFolder = Path.Combine(Path.GetTempPath(), "BatchBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Prepare sample barcode data (symbology, text, and output file name)
        var samples = new List<(BaseEncodeType Encode, string Text, string FileName)>
        {
            (EncodeTypes.Code128, "CODE128_SAMPLE", "code128.png"),
            (EncodeTypes.QR, "QR_SAMPLE_TEXT", "qr.png"),
            (EncodeTypes.DataMatrix, "DMATRIX", "datamatrix.png"),
            (EncodeTypes.Aztec, "AZTEC_SAMPLE", "aztec.png"),
            (EncodeTypes.Pdf417, "PDF417_SAMPLE", "pdf417.png")
        };

        // Generate barcode images and collect their file paths
        var imageFiles = new List<string>();
        foreach (var (encode, text, fileName) in samples)
        {
            string filePath = Path.Combine(tempFolder, fileName);
            using (var generator = new BarcodeGenerator(encode, text))
            {
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
            imageFiles.Add(filePath);
        }

        // Prepare CSV output file
        string csvPath = Path.Combine(tempFolder, "BarcodeResults.csv");
        using (var writer = new StreamWriter(csvPath))
        {
            // Write CSV header
            writer.WriteLine("FileName,CodeText,CodeTypeName,ReadingQuality,RegionX,RegionY,RegionWidth,RegionHeight,Angle");

            // Process each generated image file
            for (int i = 0; i < imageFiles.Count; i++)
            {
                string imagePath = imageFiles[i];
                if (!File.Exists(imagePath))
                {
                    Console.WriteLine($"File not found: {imagePath}");
                    continue;
                }

                try
                {
                    // Initialize the barcode reader for all supported types
                    using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
                    {
                        // Read all barcodes found in the image
                        BarCodeResult[] results = reader.ReadBarCodes();
                        foreach (var result in results)
                        {
                            var rect = result.Region.Rectangle;
                            // Build a CSV line with barcode metadata; extra arguments are ignored by String.Format
                            string line = string.Format(
                                "\"{0}\",\"{1}\",\"{2}\",{3},{4},{5},{6},{7}",
                                Path.GetFileName(imagePath),                     // File name
                                result.CodeText?.Replace("\"", "\"\""),         // Escaped code text
                                result.CodeTypeName,                             // Symbology name
                                result.ReadingQuality,                           // Quality metric
                                rect.X,                                          // Region X
                                rect.Y,                                          // Region Y
                                rect.Width,                                      // Region width
                                rect.Height,                                     // Region height
                                result.Region.Angle);                            // Rotation angle (extra argument)
                            writer.WriteLine(line);
                        }
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Skipping file due to load error: {imagePath} ({ex.Message})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing file {imagePath}: {ex.Message}");
                }
            }
        }

        Console.WriteLine($"Barcode processing complete. Results saved to: {csvPath}");
    }
}