using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Output file path
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MicroPdf417_Macro06.png");

        // Sample code text for Micro PDF417
        string codeText = "12345ABC";

        // Create and configure the barcode generator
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, codeText))
        {
            // Optional: set module size
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Set macro character to Macro06
            generator.Parameters.Barcode.Pdf417.MacroCharacters = MacroCharacter.Macro06;

            // Save as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}