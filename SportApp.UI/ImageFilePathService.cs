using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportApp.UI
{
    public static class ImageFilePathService
    {
        public static string GetImagesDirectory()
        {
            string path = Path.Combine(FileSystem.AppDataDirectory, "Images");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            return path;
        }

        public static string GetImagePath(Guid id, string extension)
            => Path.Combine(GetImagesDirectory(), $"{id}{extension}");
    }
}
