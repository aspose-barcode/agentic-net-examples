// Title: Embed HIBC LIC Barcode into a Word Document using Aspose.Words
// Description: Demonstrates generating a HIBC LIC barcode with Aspose.BarCode and inserting it into an existing Word document via Aspose.Words.
// Category-Description: This example belongs to the Aspose.BarCode and Aspose.Words integration category, showcasing how to create complex barcodes (HIBC LIC) using ComplexBarcodeGenerator and embed the resulting image into a Word file. Typical use cases include labeling, packaging, and regulatory compliance where barcode data must appear in documentation. Developers often need to combine barcode generation (EncodeTypes, ComplexBarcodeGenerator) with document automation (Document, DocumentBuilder) to produce ready‑to‑print files.
// Prompt: Embed a generated HIBC LIC barcode into an existing Word document using Aspose.Words for .NET.
// Tags: hibc, lic, barcode, embed, word, aspose.words, aspose.barcode, png, docx

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Words;
using Aspose.Drawing;

/// <summary>
/// Sample program that creates a HIBC LIC barcode and inserts it into a Word document.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode, embeds it into a document, and saves the result.
    /// </summary>
    static void Main()
    {
        const int resolution = 300;
        const string existingDocPath = "ExistingDocument.docx";
        const string outputDocPath = "DocumentWithBarcode.docx";

        // Ensure an existing Word document is present; create a simple one if missing.
        if (!File.Exists(existingDocPath))
        {
            var newDoc = new Document();
            var newBuilder = new DocumentBuilder(newDoc);
            newBuilder.Writeln("This is a sample Word document.");
            newDoc.Save(existingDocPath);
        }

        // Load the existing document for modification.
        var doc = new Document(existingDocPath);
        var builder = new DocumentBuilder(doc);

        // Prepare primary data for the HIBC LIC barcode.
        var hibcPrimary = new HIBCLICPrimaryDataCodetext
        {
            BarcodeType = EncodeTypes.HIBCCode128LIC,
            Data = new PrimaryData
            {
                ProductOrCatalogNumber = "12345",
                LabelerIdentificationCode = "A999",
                UnitOfMeasureID = 1
            }
        };

        // Generate the barcode image using the complex barcode generator.
        using (var generator = new ComplexBarcodeGenerator(hibcPrimary))
        {
            generator.Parameters.Resolution = resolution;

            using (var bitmap = generator.GenerateBarCodeImage())
            using (var imageStream = new MemoryStream())
            {
                // Save the barcode image to a memory stream in PNG format.
                generator.Save(imageStream, BarCodeImageFormat.Png);

                // Convert pixel dimensions to points (Word uses points for sizing).
                double widthPoints = (bitmap.Width * 72.0) / resolution;
                double heightPoints = (bitmap.Height * 72.0) / resolution;

                // Insert explanatory text and the barcode image into the document.
                builder.Writeln("Before barcode:");
                builder.InsertImage(imageStream.ToArray(), widthPoints, heightPoints);
                builder.Writeln("After barcode.");
            }
        }

        // Save the modified document to the specified output path.
        doc.Save(outputDocPath, Aspose.Words.SaveFormat.Docx);
        Console.WriteLine("Barcode embedded and document saved to: " + outputDocPath);
    }
}