// Title: Generate Code128 barcode with custom font using Aspose.BarCode
// Description: Demonstrates creating a Code128 barcode with the text "ABCDEF", applying a custom TrueType font, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on custom font handling. It showcases the use of BarcodeGenerator, EncodeTypes, FontMode, and Aspose.Drawing font collections to embed custom typography in barcodes—common for branding and specialized labeling scenarios. Developers often need to register external fonts and configure manual font rendering when default system fonts are insufficient.
// Prompt: Generate a Code128 barcode with text "ABCDEF" using the loaded custom font and save as "code128_alpha.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode generation, png, aspose.barcode, custom font, fontmode.manual

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;
using Aspose.Drawing.Imaging;

namespace BarcodeExample
{
    /// <summary>
    /// Provides methods to load and register a TrueType font from a file or stream
    /// into the Aspose.Drawing font collections, making it available for barcode rendering.
    /// </summary>
    public class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path.
        /// </summary>
        /// <param name="fontName">Full path to the TrueType font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream and delegate to the stream‑based method.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from a stream containing the font data.
        /// </summary>
        /// <param name="fontStream">Stream with the font bytes.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font temporarily.
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Merge the private collection into the installed collection so Aspose can use it.
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads font bytes from a stream and adds them to the specified private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to populate.</param>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Read the entire stream into a byte array.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory and copy the font data there.
            IntPtr dataPointer = System.Runtime.InteropServices.Marshal.AllocHGlobal(fontData.Length);
            try
            {
                System.Runtime.InteropServices.Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                // Register the font from the unmanaged memory block.
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released even if an exception occurs.
                System.Runtime.InteropServices.Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    /// <summary>
    /// Entry point for the barcode generation example.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Generates a Code128 barcode with custom font and saves it as a PNG file.
        /// </summary>
        static void Main()
        {
            // Determine the full path to the custom TrueType font file.
            string fontFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ClaireAmoreth.ttf");

            // Register the custom font if it exists; otherwise, inform the user.
            if (File.Exists(fontFile))
            {
                AsposeFontsLoader.RegisterFontFromFile(fontFile);
            }
            else
            {
                Console.WriteLine($"Custom font file not found: {fontFile}");
            }

            // Create a barcode generator for Code128 with the desired text.
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "ABCDEF"))
            {
                // Configure manual font rendering and specify the custom font details.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Claire Amoreth";
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

                // Save the generated barcode as a PNG image.
                generator.Save("code128_alpha.png", BarCodeImageFormat.Png);
            }

            Console.WriteLine("Barcode generated: code128_alpha.png");
        }
    }
}