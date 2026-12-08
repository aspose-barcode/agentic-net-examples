using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

class Program
{
    static void Main()
    {
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code128.pdf");
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set PDF image parameters
            generator.Parameters.Image.Pdf.IsTextAsPath = false;
            generator.Parameters.Image.Pdf.CMYKCodetextColor = new CMYKColor(0, 0, 0, 100);

            try
            {
                generator.Save(outputPath, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to save PDF: {ex.Message}");
            }
        }
    }
}