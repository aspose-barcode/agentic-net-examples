// Title: Generate QR Code and embed into PowerPoint slide
// Description: Demonstrates creating a QR Code barcode with Aspose.BarCode, converting it to PNG, and inserting the image into a PowerPoint presentation using Aspose.Slides.
// Category-Description: This example belongs to the Aspose.BarCode and Aspose.Slides integration category, showcasing how to generate barcodes (QR, DataMatrix, etc.) with the BarcodeGenerator class and embed them into Office documents via Open XML. Typical use cases include adding scannable codes to presentations, reports, or marketing materials. Developers often need to combine barcode generation with document manipulation APIs to automate content creation.
// Prompt: Generate QR Code barcode and embed barcode into PowerPoint slide using Open XML.
// Tags: qr code, barcode generation, powerpoint, openxml, aspose.barcode, aspose.slides, png, image embedding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Slides;
using Aspose.Slides.Export;

/// <summary>
/// Example program that generates a QR Code barcode and embeds it into a PowerPoint slide.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR Code, adds it to a new presentation, and saves the file.
    /// </summary>
    static void Main()
    {
        // Define output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PowerPoint file
        string pptxPath = Path.Combine(outputDir, "QrBarcodePresentation.pptx");

        // Text to encode in the QR Code
        string qrText = "Hello, Aspose!";

        // Create a QR Code generator with the desired content
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // Optional appearance settings for the QR Code
            generator.Parameters.Barcode.XDimension.Pixels = 4f;               // Size of a single module
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM; // Error correction level

            // Save the generated barcode to a memory stream in PNG format
            using (var barcodeStream = new MemoryStream())
            {
                generator.Save(barcodeStream, BarCodeImageFormat.Png);
                barcodeStream.Position = 0; // Reset stream position for reading

                // Create a new PowerPoint presentation
                using (var presentation = new Presentation())
                {
                    // Get the first slide (automatically created)
                    var slide = presentation.Slides[0];

                    // Add the barcode image to the presentation's image collection
                    var image = presentation.Images.AddImage(barcodeStream);

                    // Insert the image onto the slide as a picture frame
                    // Position (50,50) points; size 300x300 points
                    slide.Shapes.AddPictureFrame(ShapeType.Rectangle, 50, 50, 300, 300, image);

                    // Save the presentation to the specified file path
                    presentation.Save(pptxPath, SaveFormat.Pptx);
                }
            }
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Presentation saved to: {pptxPath}");
    }
}