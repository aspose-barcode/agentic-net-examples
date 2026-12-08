// Title: Server‑Side DataMatrix Barcode Generation for ASP.NET MVC
// Description: Demonstrates how to generate a DataMatrix barcode image using Aspose.BarCode and prepare an HTML <img> tag for rendering in an MVC view.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing server‑side rendering of barcodes. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to create images in common formats. Developers often need to generate barcodes on the fly for web applications, embed them in HTML, or store them for later use.
/// Prompt: Integrate DataMatrix generation into ASP.NET MVC view using server‑side rendering and an image tag.
/// Tags: datamatrix, barcode, generation, png, aspnet mvc, server-side rendering, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates server‑side generation of a DataMatrix barcode image and how to embed it in an ASP.NET MVC view.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode image, saves it, and outputs an HTML <img> tag.
    /// </summary>
    static void Main()
    {
        // Define a temporary folder that mimics a web‑accessible directory.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image.
        string imagePath = Path.Combine(outputDir, "datamatrix.png");

        // Generate a DataMatrix barcode with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Hello Aspose"))
        {
            // Set DataMatrix version (example: 32x32 modules).
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;

            // Optional: define the size of each module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the barcode as a PNG file.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Build a relative URL that an MVC view could use in an <img> tag.
        string relativePath = Path.GetFileName(imagePath);
        Console.WriteLine($"<img src=\"/images/{relativePath}\" alt=\"DataMatrix Barcode\" />");
    }
}