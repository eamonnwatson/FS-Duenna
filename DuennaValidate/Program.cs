using EW.Duenna.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DuennaValidate
{
    class Program
    {
        static void Main(string[] args)
        {
            var helpargs = new string[] { "/h", "-h", "help", "--help", "/?" };

            var ver = Assembly.GetExecutingAssembly().GetName(true).Version;
            Console.WriteLine("Duenna Validation Utility " + ver.ToString());

            if (args.Length != 1 || helpargs.Contains(args[0], StringComparer.InvariantCultureIgnoreCase))
            {
                OutputHelp();
                return;
            }

            Validate(args[0]);
            
        }

        static void Validate(string filename)
        {
            var origColor = Console.ForegroundColor;

            if (!File.Exists(filename))
            {
                Console.WriteLine($"{filename} Cannot be found.");
                return;
            }

            string contents;

            try
            {
                contents = File.ReadAllText(filename);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occured reading {filename}. ");
                Console.WriteLine(ex.Message);
                return;
            }

            //var certifyText = contents.Substring(contents.IndexOf("[CERTIFY]") + 9);
            //certifyText = certifyText.Substring(0, certifyText.IndexOf("[/CERTIFY]"));

            var certification = contents.Substring(contents.IndexOf("[CERTIFY-ID]") + 12);
            certification = certification.Substring(0, certification.IndexOf("[/CERTIFY-ID]"));

            //var newCert = GetCert(certifyText);
            var newCert = TextCertifier.CertifyTextFile(contents);

            Console.WriteLine($"Check Validation on {filename}");
            Console.Write($"Validation ID - {certification} - [");

            if (certification.Equals(newCert))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("PASSED");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("FAILED");
            }

            Console.ForegroundColor = origColor;
            Console.WriteLine("]");
        }
        
        static void OutputHelp()
        {
            Console.WriteLine();
            Console.WriteLine("Usage - DuennaValidate.exe [FileToValidate]");
        }

        //static string GetCert(string certText)
        //{
        //    using (var sha1 = SHA1.Create())
        //    {
        //        var newCert = BitConverter.ToString(sha1.ComputeHash(Encoding.UTF8.GetBytes(certText))).Replace("-", "").ToLower();
        //        return newCert;
        //    }
        //}
    }
}
