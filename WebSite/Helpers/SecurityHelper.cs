using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Security.Cryptography;

namespace WebSite.Helpers
{
    public class SecurityHelper
    {
        public string HashPassword(string pass)
        {
            try
            {
                SHA256 hash = SHA256.Create();

                var passwordBytes = Encoding.Default.GetBytes(pass);
                var hashedPassword = hash.ComputeHash(passwordBytes);
                var result = Convert.ToBase64String(hashedPassword);

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }


        public string CreateSalt(string date)
        {
            try
            {
                MD5 hash = MD5.Create();

                var saltBytes = Encoding.Default.GetBytes(date);
                var hashedSalt = hash.ComputeHash(saltBytes);
                var salt = Convert.ToBase64String(hashedSalt);

                return salt;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }


        private static void CopyTo(Stream src, Stream dest)
        {
            byte[] bytes = new byte[4096];

            int cnt;

            while ((cnt = src.Read(bytes, 0, bytes.Length)) != 0)
            {
                dest.Write(bytes, 0, cnt);
            }
        }

        public byte[] Zip(string str)
        {
            var bytes = Encoding.UTF8.GetBytes(str);

            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(mso, CompressionMode.Compress))
                {
                    //msi.CopyTo(gs);
                    CopyTo(msi, gs);
                }

                return mso.ToArray();
            }
        }

        public string Unzip(byte[] bytes)
        {
            using (var msi = new MemoryStream(bytes))
            using (var mso = new MemoryStream())
            {
                using (var gs = new GZipStream(msi, CompressionMode.Decompress))
                {
                    //gs.CopyTo(mso);
                    CopyTo(gs, mso);
                }

                return Encoding.UTF8.GetString(mso.ToArray());
            }
        }
    }
}