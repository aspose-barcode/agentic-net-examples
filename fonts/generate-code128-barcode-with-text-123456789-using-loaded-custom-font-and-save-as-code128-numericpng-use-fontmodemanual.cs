// Title: Generate Code128 barcode with custom font using Aspose.BarCode
// Description: Demonstrates creating a Code128 barcode with numeric text "123456789", applying a manually loaded TrueType font, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode font handling and barcode generation category. It shows how to load a custom font at runtime using PrivateFontCollection, configure FontMode.Manual, and generate a barcode image. Developers often need to embed specific fonts for branding or compliance, and this pattern illustrates the typical API usage (BarcodeGenerator, EncodeTypes, FontMode, and image saving) for such scenarios.
// Prompt: Generate a Code128 barcode with text "123456789" using the loaded custom font and save as "code128_numeric.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, custom font, fontmode.manual, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace BarcodeExample
{
    /// <summary>
    /// Utility class for loading custom TrueType fonts into the .NET font collection at runtime.
    /// </summary>
    public class AsposeFontsLoader
    {
        // Registers a font from a file path.
        public static void RegisterFontFromFile(string fontName)
        {
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        // Registers a font from a stream.
        public static void RegisterFontFromStream(Stream fontStream)
        {
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        // Adds font data from a stream to a PrivateFontCollection.
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);
            IntPtr dataPointer = System.Runtime.InteropServices.Marshal.AllocHGlobal(fontData.Length);
            try
            {
                System.Runtime.InteropServices.Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    class Program
    {
        /// <summary>
        /// Entry point. Loads a custom font (if available), generates a Code128 barcode with numeric text,
        /// applies the custom font using FontMode.Manual, and saves the result as a PNG image.
        /// </summary>
        static void Main()
        {
            // Path to the custom TrueType font file.
            string fontPath = "customfont.ttf";

            // Load the custom font if the file exists; otherwise continue with the default system font.
            if (File.Exists(fontPath))
            {
                AsposeFontsLoader.RegisterFontFromFile(fontPath);
            }
            else
            {
                Console.WriteLine("Custom font file not found. Proceeding with default font.");
            }

            // Create a barcode generator for Code128 with the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
            {
                // Set font handling to manual so the custom font can be applied.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

                // Specify the custom font family name and size.
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "CustomFont";
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

                // Save the generated barcode as a PNG image.
                generator.Save("code128_numeric.png", BarCodeImageFormat.Png);
            }
        }
    }
}