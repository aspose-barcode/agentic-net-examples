// Title: Export Barcode to EMF and Insert into PowerPoint Slide
// Description: Demonstrates generating a Code128 barcode, saving it as an EMF vector file, and programmatically adding it to a PowerPoint slide using Aspose APIs.
// Category-Description: This example belongs to the Aspose.BarCode and Aspose.Slides integration category. It showcases key classes such as BarcodeGenerator, BarCodeImageFormat, Presentation, and Image. Typical use cases include creating high‑quality vector barcodes for reports, marketing materials, or presentations, where developers need to export barcodes in a scalable format and embed them directly into Office documents.
// Prompt: Export a barcode as an EMF vector file and import it into a PowerPoint slide programmatically.
// Tags: barcode, code128, generation, emf, vector, powerpoint, aspose.barcode, aspose.slides, image insertion

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Slides;
using Aspose.Slides.Export;

/// <summary>
/// Generates a barcode, saves it as an EMF file, and inserts the image into a PowerPoint slide.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode creation, EMF export, and PowerPoint insertion workflow.
    /// </summary>
    static void Main()
    {
        // Define temporary output folder and file paths
        string outputFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo");
        Directory.CreateDirectory(outputFolder);

        string emfPath = Path.Combine(outputFolder, "barcode.emf");
        string pptxPath = Path.Combine(outputFolder, "presentation.pptx");

        // ------------------------------------------------------------
        // Generate barcode and save it as an EMF vector image
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            try
            {
                generator.Save(emfPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to EMF: {emfPath}");
            }
            catch (Exception ex)
            {
                // EMF export requires a licensed version of Aspose.BarCode
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error saving EMF: {ex.Message}");
                }
                return;
            }
        }

        // Verify that the EMF file was created successfully
        if (!File.Exists(emfPath))
        {
            Console.WriteLine("EMF file was not created.");
            return;
        }

        // Load the EMF file bytes for insertion into the presentation
        byte[] emfBytes = File.ReadAllBytes(emfPath);

        // ------------------------------------------------------------
        // Create a new PowerPoint presentation and add the EMF image
        // ------------------------------------------------------------
        using (var presentation = new Presentation())
        {
            // Use the first slide (created by default)
            var slide = presentation.Slides[0];

            // Add the EMF image to the presentation's image collection
            var image = presentation.Images.AddImage(emfBytes);

            // Define picture frame position and size (in points)
            float x = 0f;
            float y = 0f;
            float width = 400f;
            float height = 300f;

            // Insert the image as a picture frame shape
            slide.Shapes.AddPictureFrame(ShapeType.Rectangle, x, y, width, height, image);

            // Save the presentation to a PPTX file
            presentation.Save(pptxPath, SaveFormat.Pptx);
            Console.WriteLine($"Presentation saved: {pptxPath}");
        }
    }
}