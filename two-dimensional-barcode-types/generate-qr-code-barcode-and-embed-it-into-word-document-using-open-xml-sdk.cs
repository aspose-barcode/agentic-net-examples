// Title: Generate QR Code and embed into a Word document using Aspose.BarCode and Aspose.Words
// Description: This example creates a QR Code barcode from a URL, converts it to PNG, and inserts it into a new Word document.
// Category-Description: Demonstrates how to use Aspose.BarCode to generate QR Code barcodes and Aspose.Words (Open XML SDK) to embed the generated image into a Word document. Typical scenarios include adding dynamic barcodes to reports, invoices, or marketing materials. Developers often need to control image resolution, error correction level, and document layout when integrating barcodes into Office files.
// Prompt: Generate QR Code barcode and embed it into a Word document using Open XML SDK.
// Tags: qr code, barcode generation, word document, aspose.barcode, aspose.words, image embedding, png, openxml

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Words;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR Code barcode and inserting it into a Word document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR Code, embeds it into a new Word document, and saves the file.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated Word document.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "QrBarcodeWord.docx");

        // Create a new, empty Word document and a builder to add content.
        Document wordDoc = new Document();
        DocumentBuilder builder = new DocumentBuilder(wordDoc);

        // Text to encode in the QR Code (e.g., a URL).
        const string codeText = "https://example.com";

        // Initialize the barcode generator for QR Code with the specified text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set image resolution (DPI) and high error correction level.
            generator.Parameters.Resolution = 300; // DPI
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Generate the barcode image as a bitmap.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Save the bitmap to a memory stream in PNG format.
                using (MemoryStream ms = new MemoryStream())
                {
                    generator.Save(ms, BarCodeImageFormat.Png);

                    // Convert bitmap dimensions from pixels to points (1 point = 1/72 inch).
                    float widthPoints = (bitmap.Width * 72f) / generator.Parameters.Resolution;
                    float heightPoints = (bitmap.Height * 72f) / generator.Parameters.Resolution;

                    // Write a label and insert the QR Code image into the document.
                    builder.Write("QR Code:");
                    builder.InsertImage(ms.ToArray(), widthPoints, heightPoints);
                    builder.Writeln(); // Add a line break after the image.
                }
            }
        }

        // Save the populated Word document to the specified path.
        wordDoc.Save(outputPath, SaveFormat.Docx);
        Console.WriteLine($"Document saved to {outputPath}");
    }
}