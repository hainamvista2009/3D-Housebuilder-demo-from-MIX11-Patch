using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Media.Imaging;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System.Windows.Resources;
using System.IO;
using Microsoft.Xna.Framework.Silverlight;
/*
// Only needed temporarily to marshal across threads until graphics resources are thread-safe
public struct BitmapData
{
    public int[] Pixels;
    public int Width;
    public int Height;
}

public class ContentManager
{
    //
    // LoadTexture - Create a Texture2D from an image in our XAP
    //

    static public BitmapData LoadBitmap(string imageName)
    {
        //
        // Load a bitmap image through writeablebitmap so that we can populate our device
        // texture
        //

        StreamResourceInfo sr = Application.GetResourceStream(new Uri(imageName, UriKind.Relative));
        BitmapImage bitmapSource = new BitmapImage();
        bitmapSource.SetSource(sr.Stream);

        var wb = new WriteableBitmap(bitmapSource);
        var b = new BitmapData();
        b.Pixels = wb.Pixels;
        b.Width = wb.PixelWidth;
        b.Height = wb.PixelHeight;

        return b;
    }

    static public void LoadBitmap(Uri remoteFile, Action<BitmapData[]> cb)
    {
        //
        // Load a bitmap image through writeablebitmap so that we can populate our device
        // texture
        //
        WebClient client = new WebClient();
        client.OpenReadCompleted += delegate(object sender, OpenReadCompletedEventArgs e)
        {
            BitmapData[] bmps;
            LoadBitmap(e.Result, out bmps);

            cb(bmps);
        };

        client.OpenReadAsync(remoteFile);
    }

    static public BitmapData LoadBitmap(string imageName, int w, int h)
    {
        //
        // Load a bitmap image through writeablebitmap so that we can populate our device
        // texture
        //

        StreamResourceInfo sr = Application.GetResourceStream(new Uri(imageName, UriKind.Relative));
        BitmapImage bitmapSource = new BitmapImage();
        bitmapSource.SetSource(sr.Stream);

        var wb = new WriteableBitmap(w, h);

        ScaleTransform t = new ScaleTransform();
        t.ScaleX = (double)w / (double)bitmapSource.PixelWidth;
        t.ScaleY = (double)h / (double)bitmapSource.PixelHeight;

        Image image = new Image();
        image.Source = bitmapSource;
        wb.Render(image, t);
        wb.Invalidate();

        var b = new BitmapData();
        b.Pixels = wb.Pixels;
        b.Width = w;
        b.Height = h;

        return b;
    }

    static public void LoadBitmap(string imageName, out BitmapData[] bitmapChain)
    {
        // Load bitmap
        StreamResourceInfo sr = Application.GetResourceStream(new Uri(imageName, UriKind.Relative));
        LoadBitmap(sr.Stream, out bitmapChain);
    }

    static public void LoadBitmap(Stream imageStream, out BitmapData[] bitmapChain)
    {
        // Load bitmap
        BitmapImage source = new BitmapImage();
        source.SetSource(imageStream);

        // Get dimensions        
        int w = source.PixelWidth;
        int h = source.PixelHeight;

        if ((w % 2 != 0 && w != 1) || (h % 2 != 0 && h != 1))
            throw new InvalidOperationException("Bitmap must be power of 2.");

        // Calculate mip levels
        int mipLevels = 1;
        int maxDimension = Math.Max(w, h);
        while (maxDimension > 1)
        {
            mipLevels++;
            maxDimension /= 2;
        }

        // Create the chain
        bitmapChain = new BitmapData[mipLevels];

        // Put bitmap into a renderable image
        Image image = new Image();
        image.Source = source;

        // Generate mip level data
        for (int level = 0; level < mipLevels; level++)
        {
            var wb = new WriteableBitmap(w, h);

            // Scale to current mip level
            ScaleTransform t = new ScaleTransform();
            t.ScaleX = (double)w / (double)source.PixelWidth;
            t.ScaleY = (double)h / (double)source.PixelHeight;

            // Black out the image
            for (int c = 0; c < w * h; c++)
                wb.Pixels[c] = 0;

            // Small mip levels are rendering as white, so don't render
            if (w > 1 && h > 1)
                wb.Render(image, t);

            // Update WB
            wb.Invalidate();

            // Grab pixel data
            var b = new BitmapData();
            b.Pixels = wb.Pixels;
            b.Width = w;
            b.Height = h;
            bitmapChain[level] = b;

            // Shrink for the next level
            if (w != 1)
                w /= 2;
            if (h != 1)
                h /= 2;
        }
    }


    static public Texture2D LoadTexture(GraphicsDevice device, BitmapData bitmap)
    {
        Texture2D tex = new Texture2D(device, bitmap.Width, bitmap.Height, true, SurfaceFormat.Color);
        tex.SetData<int>(bitmap.Pixels);
        return tex;
    }

    static public Texture2D LoadTexture(GraphicsDevice device, BitmapData[] bitmap)
    {
        Texture2D tex = new Texture2D(device, bitmap[0].Width, bitmap[0].Height, true, SurfaceFormat.Color);

        // Set mipmap levels
        for (int level = 0; level < bitmap.Length; level++)
            tex.SetData<int>(level, null, bitmap[level].Pixels, 0, bitmap[level].Width * bitmap[level].Height);

        return tex;
    }
}
*/

public class ContentManager
{
    //
    // LoadTexture - Create a Texture2D from an image in our XAP
    //

    static public Texture2D LoadBitmap(string imageName)
    {
        //
        // Load a bitmap image through writeablebitmap so that we can populate our device
        // texture
        //

        StreamResourceInfo sr = Application.GetResourceStream(new Uri(imageName, UriKind.Relative));
        BitmapImage bs = new BitmapImage();
        bs.SetSource(sr.Stream);

        Texture2D t = new Texture2D(GraphicsDeviceManager.Current.GraphicsDevice, bs.PixelWidth, bs.PixelHeight, false, SurfaceFormat.Color);
        bs.CopyTo(t);

        return t;
    }

    static public void LoadBitmap(Uri remoteFile, object udata, Action<Texture2D, object> cb)
    {
        //
        // Load a bitmap image through writeablebitmap so that we can populate our device
        // texture
        //
        WebClient client = new WebClient();
        client.OpenReadCompleted += delegate(object sender, OpenReadCompletedEventArgs e)
        {
            BitmapImage bs = new BitmapImage();
            if (e.Error != null)
            {
                cb(null, udata);
                return;
            }
            bs.SetSource(e.Result);

            //Texture2D tex = new Texture2D(GraphicsDeviceManager.Current.GraphicsDevice, bs.PixelWidth, bs.PixelHeight, false, SurfaceFormat.Color);
            //bs.CopyTo(tex);
            
            // Get dimensions        
            int w = bs.PixelWidth;
            int h = bs.PixelHeight;

            if ((w % 2 != 0 && w != 1) || (h % 2 != 0 && h != 1))
                throw new InvalidOperationException("Bitmap must be power of 2.");

            // Calculate mip levels
            int mipLevels = 1;
            int maxDimension = Math.Max(w, h);
            while (maxDimension > 1)
            {
                mipLevels++;
                maxDimension /= 2;
            }

            // Create the chain
            Texture2D tex = new Texture2D(GraphicsDeviceManager.Current.GraphicsDevice, w, h, true, SurfaceFormat.Color);

            // Put bitmap into a renderable image
            Image image = new Image();
            image.Source = bs;

            // Generate mip level data
            for (int level = 0; level < mipLevels; level++)
            {
                var wb = new WriteableBitmap(w, h);

                // Scale to current mip level
                ScaleTransform t = new ScaleTransform();
                t.ScaleX = (double)w / (double)bs.PixelWidth;
                t.ScaleY = (double)h / (double)bs.PixelHeight;

                // Black out the image
                for (int c = 0; c < w * h; c++)
                    wb.Pixels[c] = 0;

                // Small mip levels are rendering as white, so don't render
                if (w > 1 && h > 1)
                    wb.Render(image, t);

                // Update WB
                wb.Invalidate();

                // Grab pixel data
                wb.CopyTo(tex, level, null, 0, 0);

                // Shrink for the next level
                if (w != 1)
                    w /= 2;
                if (h != 1)
                    h /= 2;
            }

            cb(tex, udata);
        };

        client.OpenReadAsync(remoteFile);
    }

    static public Texture2D LoadBitmap(string imageName, int w, int h)
    {
        //
        // Load a bitmap image through writeablebitmap so that we can populate our device
        // texture
        //

        StreamResourceInfo sr = Application.GetResourceStream(new Uri(imageName, UriKind.Relative));
        BitmapImage bs = new BitmapImage();
        bs.SetSource(sr.Stream);

        var wb = new WriteableBitmap(w, h);

        ScaleTransform t = new ScaleTransform();
        t.ScaleX = (double)w / (double)bs.PixelWidth;
        t.ScaleY = (double)h / (double)bs.PixelHeight;

        Image image = new Image();
        image.Source = bs;
        wb.Render(image, t);
        wb.Invalidate();

        Texture2D tex = new Texture2D(GraphicsDeviceManager.Current.GraphicsDevice, wb.PixelWidth, wb.PixelHeight, false, SurfaceFormat.Color);
        wb.CopyTo(tex);

        return tex;
    }

    static public Texture2D LoadBitmapAndMip(string imageName)
    {
        // Load bitmap
        StreamResourceInfo sr = Application.GetResourceStream(new Uri(imageName, UriKind.Relative));
        BitmapImage bs = new BitmapImage();
        bs.SetSource(sr.Stream);

        // Get dimensions        
        int w = bs.PixelWidth;
        int h = bs.PixelHeight;

        if ((w % 2 != 0 && w != 1) || (h % 2 != 0 && h != 1))
            throw new InvalidOperationException("Bitmap must be power of 2.");

        // Calculate mip levels
        int mipLevels = 1;
        int maxDimension = Math.Max(w, h);
        while (maxDimension > 1)
        {
            mipLevels++;
            maxDimension /= 2;
        }

        // Create the chain
        Texture2D tex = new Texture2D(GraphicsDeviceManager.Current.GraphicsDevice, w, h, true, SurfaceFormat.Color);

        // Put bitmap into a renderable image
        Image image = new Image();
        image.Source = bs;

        // Generate mip level data
        for (int level = 0; level < mipLevels; level++)
        {
            var wb = new WriteableBitmap(w, h);

            // Scale to current mip level
            ScaleTransform t = new ScaleTransform();
            t.ScaleX = (double)w / (double)bs.PixelWidth;
            t.ScaleY = (double)h / (double)bs.PixelHeight;

            // Black out the image
            for (int c = 0; c < w * h; c++)
                wb.Pixels[c] = 0;

            // Small mip levels are rendering as white, so don't render
            if (w > 1 && h > 1)
                wb.Render(image, t);

            // Update WB
            wb.Invalidate();

            // Grab pixel data
            wb.CopyTo(tex, level, null, 0, 0);

            // Shrink for the next level
            if (w != 1)
                w /= 2;
            if (h != 1)
                h /= 2;
        }

        return tex;
    }
}
