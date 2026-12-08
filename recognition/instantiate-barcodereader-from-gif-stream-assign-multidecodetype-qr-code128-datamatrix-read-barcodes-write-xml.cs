// Title: Read Multiple Barcode Types from a GIF Stream and Export Results to XML
// Description: Demonstrates how to generate QR, Code128, and DataMatrix barcodes, combine them into a GIF image, read them using BarCodeReader with specific decode types, and export the reader state to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating multi‑symbology decoding from a single image stream. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for reading multiple DecodeType values, and ExportToXml for persisting the reader state. Developers working with batch scanning, image‑based barcode processing, or needing to log recognition results will find this pattern useful.
// Prompt: Instantiate BarCodeReader from GIF stream, assign MultiDecodeType QR, Code128, DataMatrix, read barcodes, write XML.
// Tags: barcode,qr,code128,datamatrix,recognition,multidecode,xml,aspose.barcode,gif,stream

using System;
using System.IO;
using System.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generation of multiple barcode types, combination into a GIF,
/// multi‑symbology decoding, and exporting the reader state to XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates QR, Code128, and DataMatrix barcodes,
    /// merges them into a GIF image, reads them with a BarCodeReader configured for
    /// specific decode types, and writes the reader state to an XML file.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for output files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarCodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate individual barcode images
        Bitmap qrBitmap;
        Bitmap code128Bitmap;
        Bitmap dataMatrixBitmap;

        // QR code generation
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "QR_SAMPLE"))
        {
            qrBitmap = generator.GenerateBarCodeImage();
        }

        // Code128 generation
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "CODE128"))
        {
            code128Bitmap = generator.GenerateBarCodeImage();
        }

        // DataMatrix generation
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "DMATRIX"))
        {
            dataMatrixBitmap = generator.GenerateBarCodeImage();
        }

        // Combine the three barcodes into one vertical image with spacing
        Bitmap[] bitmaps = new[] { qrBitmap, code128Bitmap, dataMatrixBitmap };
        int spacing = 10;
        int combinedWidth = bitmaps.Max(b => b.Width);
        int combinedHeight = bitmaps.Sum(b => b.Height) + (bitmaps.Length - 1) * spacing;

        using (Bitmap combinedBitmap = new Bitmap(combinedWidth, combinedHeight))
        {
            using (Graphics g = Graphics.FromImage(combinedBitmap))
            {
                int y = 0;
                foreach (Bitmap bmp in bitmaps)
                {
                    g.DrawImage(bmp, 0, y);
                    y += bmp.Height + spacing;
                }
            }

            // Save combined image to a GIF stream
            using (MemoryStream gifStream = new MemoryStream())
            {
                combinedBitmap.Save(gifStream, ImageFormat.Gif);
                gifStream.Position = 0; // Reset stream position for reading

                // Read barcodes from the GIF stream with specific decode types
                using (BarCodeReader reader = new BarCodeReader(gifStream, DecodeType.QR, DecodeType.Code128, DecodeType.DataMatrix))
                {
                    BarCodeResult[] results = reader.ReadBarCodes();

                    Console.WriteLine("Detected barcodes:");
                    foreach (BarCodeResult result in results)
                    {
                        Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                    }

                    // Export reader state to XML for later analysis or debugging
                    string xmlPath = Path.Combine(tempFolder, "reader_state.xml");
                    using (FileStream xmlFile = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                    {
                        reader.ExportToXml(xmlFile);
                    }
                    Console.WriteLine($"Reader state exported to: {xmlPath}");
                }
            }
        }

        // Clean up generated bitmaps
        qrBitmap.Dispose();
        code128Bitmap.Dispose();
        dataMatrixBitmap.Dispose();
    }
}