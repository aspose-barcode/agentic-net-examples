// Title: Save PDF417 barcode as EMF and embed into Word document
// Description: Demonstrates generating a PDF417 barcode, saving it as an EMF vector image, and inserting it into a Word document using Aspose libraries.
// Category-Description: This example belongs to the Aspose.BarCode generation and Aspose.Words document manipulation category. It showcases the use of BarcodeGenerator (Aspose.BarCode.Generation) to create a PDF417 barcode, the BarCodeImageFormat.Emf for vector output, and Document/DocumentBuilder (Aspose.Words) to embed the image into a DOCX file. Developers often need to programmatically add high‑resolution barcodes to reports, invoices, or labels while preserving scalability in Office documents.
// Prompt: Save a PDF417 barcode as an EMF vector file and embed it into a Word document.
// Tags: pdf417, barcode, emf, word, embed, generation, aspose.barcode, aspose.words

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Words;
using Aspose.Words.Drawing;
using Aspose.Drawing;

/// <summary>
/// Generates a PDF417 barcode, saves it as an EMF vector image, and embeds it into a Word document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode creation, EMF conversion, and Word document insertion.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare output directory and file path
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string docPath = Path.Combine(outputDir, "Pdf417Barcode.docx");

        // --------------------------------------------------------------------
        // Define barcode parameters
        // --------------------------------------------------------------------
        const int resolution = 300;               // DPI for barcode rendering
        const int leftPosition = 10;               // Horizontal offset (points) from page left edge
        const int topPosition = 20;                // Vertical offset (points) from page top edge
        string codeText = "Aspose.Barcode Pdf417 Example";

        // --------------------------------------------------------------------
        // Create a PDF417 barcode generator
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, codeText))
        {
            generator.Parameters.Resolution = resolution; // Set rendering resolution

            // Generate a bitmap to obtain the image dimensions (required for size calculation)
            using (Bitmap image = generator.GenerateBarCodeImage())
            {
                // ----------------------------------------------------------------
                // Save the barcode as an EMF vector image into a memory stream
                // ----------------------------------------------------------------
                using (var imageStream = new MemoryStream())
                {
                    try
                    {
                        generator.Save(imageStream, BarCodeImageFormat.Emf);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to save EMF format. Evaluation license may restrict this operation.");
                        Console.WriteLine("Error: " + ex.Message);
                        return;
                    }

                    // ----------------------------------------------------------------
                    // Initialize a new Word document and builder
                    // ----------------------------------------------------------------
                    Document wordDoc = new Document();
                    DocumentBuilder builder = new DocumentBuilder(wordDoc);

                    // Write introductory text before the barcode
                    builder.Write("First Sentence.");

                    // Convert image dimensions from pixels to points (1 inch = 72 points)
                    float widthPoints = (image.Width * 72f) / resolution;
                    float heightPoints = (image.Height * 72f) / resolution;

                    // Insert the EMF barcode as a floating image with specified positioning and wrapping
                    builder.InsertImage(
                        imageStream.ToArray(),
                        RelativeHorizontalPosition.Page,
                        leftPosition,
                        RelativeVerticalPosition.Page,
                        topPosition,
                        widthPoints,
                        heightPoints,
                        WrapType.Square);

                    // Write trailing text after the barcode
                    builder.Write("Second Sentence.");

                    // Save the populated Word document to disk
                    wordDoc.Save(docPath, SaveFormat.Docx);
                }
            }
        }

        // Inform the user that the process completed successfully
        Console.WriteLine("Barcode EMF embedded into Word document successfully.");
        Console.WriteLine("Document saved at: " + docPath);
    }
}