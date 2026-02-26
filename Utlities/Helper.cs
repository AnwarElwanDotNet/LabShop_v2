namespace LapShop;

public static class Helper
{
    public static async Task<string> UploadImage(List<IFormFile> Files, string folderName)
    {
        string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Uploads\" + folderName);


        if (!Directory.Exists(uploadPath))
        {
            Directory.CreateDirectory(uploadPath);
        }

        foreach (var file in Files)
        {
            if (file.Length > 0)
            {
                string ImageName = Guid.NewGuid().ToString() +
                                   DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day + ".jpg";
                var filePath = Path.Combine(uploadPath, ImageName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await file.CopyToAsync(stream);
                }

                return ImageName;
            }
        }

        return string.Empty;
    }
}
