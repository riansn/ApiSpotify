namespace APISpotify.Src.Extensions
{
    public static class ByteExtensions
    {
        public static string ToBase64(this byte[] value)
        {
            return Convert.ToBase64String(value);
        }
    }
}
