// Title: Read Multiple Barcodes from a JPEG Stream and Export to CSV
// Description: This example generates Code128 and PDF417 barcodes, merges them into a single JPEG image, reads both symbologies using Aspose.BarCode's BarCodeReader, and writes the decoded values to a CSV file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition with multi‑symbology decoding. It shows how to combine generated barcodes, use BarCodeReader with multiple DecodeType values, and export results. Typical use cases include batch scanning, inventory processing, and automated data extraction where several barcode types appear in one image.
// Prompt: Instantiate BarCodeReader from JPEG stream, assign MultiDecodeType Code128 and PDF417, read barcodes, export CSV.
// Tags: barcode, code128, pdf417, multidecode, csv, aspose.barcode, barcodereader, image processing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating, combining, and reading multiple barcode symbologies,
/// then exporting the decoded data to a CSV file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a temporary working directory, generates barcodes,
    /// combines them into a JPEG, reads them with BarCodeReader, and writes results to CSV.
    /// </summary>
    static void Main()
    {
        // Create temporary working directory
        string workDir = Path.Combine(Path.GetTempPath(), "BarCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Paths for output files
        string combinedImagePath = Path.Combine(workDir, "combined.jpg");
        string csvPath = Path.Combine(workDir, "results.csv");

        // Generate Code128 barcode
        using (var code128Gen = new BarcodeGenerator(EncodeTypes.Code128, "CODE128DATA"))
        {
            using (var ms128 = new MemoryStream())
            {
                code128Gen.Save(ms128, BarCodeImageFormat.Png);
                ms128.Position = 0;
                using (var bmp128 = new Bitmap(ms128))
                {
                    // Generate PDF417 barcode
                    using (var pdf417Gen = new BarcodeGenerator(EncodeTypes.Pdf417, "PDF417DATA"))
                    {
                        using (var ms417 = new MemoryStream())
                        {
                            pdf417Gen.Save(ms417, BarCodeImageFormat.Png);
                            ms417.Position = 0;
                            using (var bmp417 = new Bitmap(ms417))
                            {
                                // Combine both barcodes into one image
                                int totalWidth = bmp128.Width + bmp417.Width;
                                int totalHeight = Math.Max(bmp128.Height, bmp417.Height);
                                using (var combinedBmp = new Bitmap(totalWidth, totalHeight))
                                {
                                    using (var g = Graphics.FromImage(combinedBmp))
                                    {
                                        g.DrawImage(bmp128, 0, 0);
                                        g.DrawImage(bmp417, bmp128.Width, 0);
                                    }

                                    // Save combined image as JPEG to a stream
                                    using (var combinedStream = new MemoryStream())
                                    {
                                        combinedBmp.Save(combinedStream, ImageFormat.Jpeg);
                                        combinedStream.Position = 0;

                                        // Save JPEG to file (optional, for inspection)
                                        using (var fileStream = new FileStream(combinedImagePath, FileMode.Create, FileAccess.Write))
                                        {
                                            combinedStream.CopyTo(fileStream);
                                        }

                                        // Prepare decode types for multi‑symbology reading
                                        BaseDecodeType decodeCode128 = DecodeType.Code128;
                                        BaseDecodeType decodePdf417 = DecodeType.Pdf417;

                                        // Read barcodes from the JPEG stream
                                        using (var reader = new BarCodeReader(combinedStream, decodeCode128, decodePdf417))
                                        {
                                            BarCodeResult[] results = reader.ReadBarCodes();

                                            // Export results to CSV
                                            using (var writer = new StreamWriter(csvPath, false))
                                            {
                                                writer.WriteLine("CodeType,CodeText");
                                                foreach (var result in results)
                                                {
                                                    string line = $"{result.CodeTypeName},{result.CodeText}";
                                                    writer.WriteLine(line);
                                                }
                                            }

                                            // Output to console for verification
                                            Console.WriteLine($"Barcodes read: {results.Length}");
                                            foreach (var result in results)
                                            {
                                                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine($"Combined image saved to: {combinedImagePath}");
        Console.WriteLine($"CSV results saved to: {csvPath}");
    }
}