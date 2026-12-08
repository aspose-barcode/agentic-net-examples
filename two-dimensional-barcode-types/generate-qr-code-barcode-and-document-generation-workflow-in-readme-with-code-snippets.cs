// Title: QR Code Generation and README Documentation Example
// Description: Demonstrates generating a QR Code image with Aspose.BarCode and creating a README file containing the code snippet.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to configure QR Code parameters, set visual properties, and export the image. It also illustrates file I/O for documentation purposes, a common task for developers integrating barcode creation into automated pipelines or documentation workflows.
// Prompt: Generate QR Code barcode and document generation workflow in README with code snippets.
// Tags: qr code, barcode generation, readme creation, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates QR Code generation using Aspose.BarCode and creates a README with the example code.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a QR Code image, saves it, and writes a README file with the sample code.
    /// </summary>
    static void Main()
    {
        // -------------------------------------------------
        // Prepare output folder
        // -------------------------------------------------
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // -------------------------------------------------
        // Define QR code data
        // -------------------------------------------------
        string qrText = "https://example.com";

        // -------------------------------------------------
        // Generate QR Code image and save as PNG
        // -------------------------------------------------
        string qrPath = Path.Combine(outputDir, "qr.png");
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            // QR-specific parameters
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;
            generator.Parameters.Barcode.QR.Version = QRVersion.Auto;

            // General appearance settings
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            generator.Parameters.Resolution = 300f;
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode image
            generator.Save(qrPath, BarCodeImageFormat.Png);
        }

        // -------------------------------------------------
        // Create README file with embedded code snippet
        // -------------------------------------------------
        string readmePath = Path.Combine(outputDir, "README.md");
        string readmeContent = @"# QR Code Generation Example

This example demonstrates how to generate a QR Code image using **Aspose.BarCode**.

```csharp
using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

class Program
{
    static void Main()
    {
        string outputDir = ""./Output"";
        Directory.CreateDirectory(outputDir);

        string qrText = ""https://example.com"";
        string qrPath = Path.Combine(outputDir, ""qr.png"");

        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrText))
        {
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;
            generator.Parameters.Barcode.QR.Version = QRVersion.Auto;

            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            generator.Parameters.Resolution = 300f;
            generator.Parameters.Barcode.XDimension.Point = 2f;

            generator.Save(qrPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($""QR Code saved to: {qrPath}"");
    }
}
```";

        File.WriteAllText(readmePath, readmeContent);

        // -------------------------------------------------
        // Inform the user about generated files
        // -------------------------------------------------
        Console.WriteLine($"QR Code image generated at: {qrPath}");
        Console.WriteLine($"README file created at: {readmePath}");
    }
}