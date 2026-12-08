// Title: Barcode Generation with Per‑Side Padding for Multiple Symbologies
// Description: Demonstrates how to generate barcodes of different symbologies while applying distinct padding values to each side. The example creates PNG files showing the effect of custom padding.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and padding parameters. Developers often need to customize barcode appearance for reports, labels, or UI elements, requiring fine‑grained control over margins per side. The snippet shows how to set per‑side padding, enable a border, and save images for various symbologies in a single workflow.
// Prompt: Create a utility that applies different padding values per side for various barcode symbologies in a single workflow.
// Tags: barcode symbology, padding, generation, png, aspose.barcode, encode types, border

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates barcode images for several symbologies, applying individual padding values per side.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates an output folder, defines barcode specifications,
    /// generates each barcode with custom padding, and saves the images as PNG files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary output folder for the generated images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine($"Output folder: {outputFolder}");

        // Define a list of barcode specifications, each with its own padding values
        var specs = new List<BarcodeSpec>
        {
            new BarcodeSpec
            {
                SymbologyName = "Code128",
                CodeText = "CODE128_SAMPLE",
                PaddingLeft = 5f,
                PaddingTop = 10f,
                PaddingRight = 15f,
                PaddingBottom = 20f
            },
            new BarcodeSpec
            {
                SymbologyName = "QR",
                CodeText = "QR_SAMPLE_TEXT",
                PaddingLeft = 2f,
                PaddingTop = 2f,
                PaddingRight = 2f,
                PaddingBottom = 2f
            },
            new BarcodeSpec
            {
                SymbologyName = "DataMatrix",
                CodeText = "DMX",
                PaddingLeft = 8f,
                PaddingTop = 4f,
                PaddingRight = 8f,
                PaddingBottom = 4f
            },
            new BarcodeSpec
            {
                SymbologyName = "Pdf417",
                CodeText = "PDF417_SAMPLE",
                PaddingLeft = 12f,
                PaddingTop = 6f,
                PaddingRight = 12f,
                PaddingBottom = 6f
            },
            new BarcodeSpec
            {
                SymbologyName = "Aztec",
                CodeText = "AZTEC",
                PaddingLeft = 3f,
                PaddingTop = 7f,
                PaddingRight = 3f,
                PaddingBottom = 7f
            }
        };

        // Iterate over each specification, generate the barcode, and save it
        foreach (var spec in specs)
        {
            // Resolve the symbology name to the corresponding EncodeTypes enum value using reflection
            var field = typeof(EncodeTypes).GetField(spec.SymbologyName);
            if (field == null)
            {
                Console.WriteLine($"Unknown symbology: {spec.SymbologyName}");
                continue;
            }

            BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
            string fileName = $"{spec.SymbologyName}_{Guid.NewGuid().ToString("N")}.png";
            string filePath = Path.Combine(outputFolder, fileName);

            // Create a BarcodeGenerator for the current symbology and set its parameters
            using (var generator = new BarcodeGenerator(encodeType, spec.CodeText))
            {
                // Apply individual padding values (in points) to each side
                generator.Parameters.Barcode.Padding.Left.Point = spec.PaddingLeft;
                generator.Parameters.Barcode.Padding.Top.Point = spec.PaddingTop;
                generator.Parameters.Barcode.Padding.Right.Point = spec.PaddingRight;
                generator.Parameters.Barcode.Padding.Bottom.Point = spec.PaddingBottom;

                // Enable a thin visible border to illustrate the padding effect
                generator.Parameters.Border.Visible = true;
                generator.Parameters.Border.Width.Point = 0.5f;

                // Save the generated barcode as a PNG image
                generator.Save(filePath, BarCodeImageFormat.Png);
            }

            Console.WriteLine($"Generated {spec.SymbologyName} barcode at: {filePath}");
        }

        Console.WriteLine("Barcode generation completed.");
    }

    /// <summary>
    /// Simple data holder for barcode generation parameters, including per‑side padding.
    /// </summary>
    class BarcodeSpec
    {
        public string SymbologyName { get; set; }
        public string CodeText { get; set; }
        public float PaddingLeft { get; set; }
        public float PaddingTop { get; set; }
        public float PaddingRight { get; set; }
        public float PaddingBottom { get; set; }
    }
}