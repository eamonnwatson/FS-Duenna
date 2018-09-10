using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EW.Duenna.Util
{
    public static class TextCertifier
    {
        public static string CertifyTextFile(string textContents)
        {
            var certifyText = textContents.Substring(textContents.IndexOf("[CERTIFY]") + 9);
            certifyText = certifyText.Substring(0, certifyText.IndexOf("[/CERTIFY]"));

            using (var sha1 = SHA1.Create())
            {
                return BitConverter.ToString(sha1.ComputeHash(Encoding.UTF8.GetBytes(certifyText))).Replace("-", "").ToLower();
            }
        }
    }
}
