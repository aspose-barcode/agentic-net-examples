// Title: Generate Codabar barcode with custom start/stop symbols and embed in Word document
// Description: Demonstrates creating a Codabar barcode with start symbol C and stop symbol D, converting it to an image, and inserting the image into a Word document.
// Category-Description: This example belongs to the Aspose.BarCode for .NET barcode generation category, illustrating how to configure Codabar symbology parameters, render the barcode as a bitmap, and embed the resulting image into a Microsoft Word file using Aspose.Words. Developers working with barcode creation and document automation often need to generate barcodes programmatically and place them into reports, invoices, or labels; this snippet shows the typical workflow with key classes such as BarcodeGenerator, Bitmap, Document, and DocumentBuilder.
// Prompt: Generate a Codabar barcode with start symbol C, stop symbol D, and embed the image in a Word document.
// Tags: codabar, barcode generation, word document, aspose.barcode, aspose.words, image embedding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Words;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Codabar barcode with custom start/stop symbols and embedding it into a Word document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, converts it to PNG, and inserts it into a DOCX file.
    /// </summary>
    static void Main()
    {
        // Define the output path for the generated Word document.
        string outputDoc = Path.Combine(Directory.GetCurrentDirectory(), "CodabarCtoD.docx");

        // Initialize the barcode generator for Codabar symbology with the data "12345".
        using (var generator = new BarcodeGenerator(EncodeTypes.Codabar, "12345"))
        {
            // Configure the start and stop symbols to C and D respectively.
            generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.C;
            generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.D;

            // Generate the barcode image as a bitmap to obtain its dimensions.
            using (Bitmap bitmap = generator.GenerateBarCodeImage())
            {
                // Set the resolution (DPI) that will be used for size conversion when inserting into Word.
                int resolution = 300;

                // Save the bitmap to a memory stream in PNG format.
                using (var imageStream = new MemoryStream())
                {
                    bitmap.Save(imageStream, ImageFormat.Png);
                    byte[] imageBytes = imageStream.ToArray();

                    // Create a new Word document and a builder to edit its contents.
                    Document doc = new Document();
                    DocumentBuilder builder = new DocumentBuilder(doc);

                    // Convert bitmap dimensions from pixels to points (1 point = 1/72 inch).
                    float widthPoints = (bitmap.Width * 72f) / resolution;
                    float heightPoints = (bitmap.Height * 72f) / resolution;

                    // Insert the PNG image into the document with the calculated size.
                    builder.InsertImage(imageBytes, widthPoints, heightPoints);

                    // Save the document in DOCX format to the specified path.
                    doc.Save(outputDoc, SaveFormat.Docx);
                }
            }
        }

        // Inform the user that the document has been created.
        Console.WriteLine("Word document created: " + outputDoc);
    }
}