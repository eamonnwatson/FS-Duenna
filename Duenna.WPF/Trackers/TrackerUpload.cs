using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Duenna.WPF.Trackers
{
    class TrackerUpload
    {
        private TrackerUpload() { }

        public static async Task<string> Upload(string url, UploadFile filename)
        {
            var resp = await Upload((HttpWebRequest)WebRequest.Create(url), filename, new NameValueCollection());

            using (var s = resp.GetResponseStream())
            {
                using (var sr = new StreamReader(s))
                {
                    return sr.ReadToEnd();
                }
            }
        }

        private static async Task<HttpWebResponse> Upload(HttpWebRequest req, UploadFile filename, NameValueCollection form)
        {
            var mimeparts = new List<MimePart>();

            try
            {
                foreach (string key in form.AllKeys)
                {
                    var part = new StringMimePart();

                    part.Headers["Content-Disposition"] = "form-data; name=\"" + key + "\"";
                    part.StringData = form[key];
                    mimeparts.Add(part);
                }

                var nameIndex = 0;
                var file = filename;

                var streampart = new StreamMimePart();

                if (string.IsNullOrEmpty(file.FieldName))
                    file.FieldName = "file" + nameIndex++;

                streampart.Headers["Content-Disposition"] = "form-data; name=\"datafile\"; filename=\"" + file.FileName + "\"";
                streampart.Headers["Content-Type"] = file.ContentType;

                streampart.SetStream(file.Data);

                mimeparts.Add(streampart);

                var boundary = "----------" + DateTime.Now.Ticks.ToString("x");

                req.ContentType = "multipart/form-data; boundary=" + boundary;
                req.Method = "POST";

                long contentLength = 0;

                var _footer = Encoding.UTF8.GetBytes("--" + boundary + "--\r\n");

                foreach (var part in mimeparts)
                {
                    contentLength += part.GenerateHeaderFooterData(boundary);
                }

                req.ContentLength = contentLength + _footer.Length;

                var buffer = new byte[8192];
                var afterFile = Encoding.UTF8.GetBytes("\r\n");
                int read;

                using (var s = await req.GetRequestStreamAsync())
                {
                    foreach (var part in mimeparts)
                    {
                        s.Write(part.Header, 0, part.Header.Length);

                        while ((read = part.Data.Read(buffer, 0, buffer.Length)) > 0)
                            s.Write(buffer, 0, read);

                        part.Data.Dispose();

                        s.Write(afterFile, 0, afterFile.Length);
                    }

                    s.Write(_footer, 0, _footer.Length);
                }

                return (HttpWebResponse)await req.GetResponseAsync();

            }
            catch
            {
                foreach (var part in mimeparts)
                    if (part.Data != null)
                        part.Data.Dispose();

                throw;
            }
        }
    }

    abstract class MimePart
    {
        private NameValueCollection _headers = new NameValueCollection();
        private byte[] _header;

        public NameValueCollection Headers
        {
            get { return _headers; }
        }

        public byte[] Header
        {
            get { return _header; }
        }

        public long GenerateHeaderFooterData(string boundary)
        {
            var sb = new StringBuilder();

            sb.Append("--");
            sb.Append(boundary);
            sb.AppendLine();
            foreach (string key in _headers.AllKeys)
            {
                sb.Append(key);
                sb.Append(": ");
                sb.AppendLine(_headers[key]);
            }
            sb.AppendLine();

            _header = Encoding.UTF8.GetBytes(sb.ToString());

            return _header.Length + Data.Length + 2;
        }

        public abstract Stream Data { get; }
    }

    class StringMimePart : MimePart
    {
        Stream _data;

        public string StringData
        {
            set
            {
                _data = new MemoryStream(Encoding.UTF8.GetBytes(value));
            }
        }

        public override Stream Data
        {
            get
            {
                return _data;
            }
        }
    }

    class StreamMimePart : MimePart
    {
        Stream _data;

        public void SetStream(Stream stream)
        {
            _data = stream;
        }

        public override Stream Data
        {
            get
            {
                return _data;
            }
        }
    }

    class UploadFile
    {
        public UploadFile(Stream data, string fieldName, string fileName, string contentType)
        {
            Data = data;
            FieldName = fieldName;
            FileName = fileName;
            ContentType = contentType;
        }

        public UploadFile(string fileName, string fieldName, string contentType)
            : this(File.OpenRead(fileName), fieldName, Path.GetFileName(fileName), contentType)
        { }

        public UploadFile(string fileName)
            : this(fileName, null, "application/octet-stream")
        { }

        public Stream Data { get; set; }

        public string FieldName { get; set; }

        public string FileName { get; set; }

        public string ContentType { get; set; }
    }

}
