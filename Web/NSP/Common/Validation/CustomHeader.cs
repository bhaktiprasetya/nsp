using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace NSP.Common.Validation
{
    public class CustomFilterAttribute : ActionFilterAttribute
    {
        private const string CspNonceItemKey = "CspNonce";
        private static readonly Regex StyleTagRegex = new Regex("<style(?![^>]*\\bnonce=)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex ScriptTagRegex = new Regex("<script(?![^>]*\\bnonce=)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var nonce = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            var response = filterContext.HttpContext.Response;

            filterContext.HttpContext.Items[CspNonceItemKey] = nonce;

            response.Headers.Remove("X-Content-Type-Options");
            response.Headers.Remove("Strict-Transport-Security");
            response.Headers.Remove("X-Xss-Protection");
            response.Headers.Remove("Content-Security-Policy");

            response.AddHeader("X-Content-Type-Options", "nosniff");
            response.AddHeader("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
            response.AddHeader("X-Xss-Protection", "1; mode=block");
            response.AddHeader("Content-Security-Policy", BuildCsp(nonce));

            base.OnActionExecuting(filterContext);
        }

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            var nonce = filterContext.HttpContext.Items[CspNonceItemKey] as string;
            var contentResult = filterContext.Result as ContentResult;

            if (string.IsNullOrEmpty(nonce))
            {
                base.OnResultExecuting(filterContext);
                return;
            }

            if (contentResult != null
                && !string.IsNullOrEmpty(contentResult.Content)
                && IsHtmlResponse(contentResult.ContentType))
            {
                contentResult.Content = AddNonce(contentResult.Content, nonce);
            }
            else if (filterContext.Result is ViewResultBase)
            {
                filterContext.HttpContext.Response.Filter = new CspNonceInjectingFilter(filterContext.HttpContext.Response.Filter, filterContext.HttpContext.Response, nonce);
            }

            base.OnResultExecuting(filterContext);
        }

        public void OnException(ExceptionContext filterContext)
        {
            filterContext.HttpContext.Response.StatusCode = 403;
            filterContext.Result = new HttpStatusCodeResult(403);
        }

        private static bool IsHtmlResponse(string contentType)
        {
            return contentType != null
                && contentType.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string AddNonce(string html, string nonce)
        {
            html = StyleTagRegex.Replace(html, $"<style nonce=\"{nonce}\"");
            return ScriptTagRegex.Replace(html, $"<script nonce=\"{nonce}\"");
        }

        private static string BuildCsp(string nonce)
        {
            return $"default-src 'self'; base-uri 'self'; frame-src 'self' https://access.toyota.co.id; form-action 'self'; frame-ancestors 'self'; object-src 'none'; style-src 'self' 'nonce-{nonce}'; script-src 'self' 'nonce-{nonce}' http://www.w3.org/2000/svg; img-src 'self' data:";
        }

        private sealed class CspNonceInjectingFilter : Stream
        {
            private readonly Stream _baseStream;
            private readonly System.Web.HttpResponseBase _response;
            private readonly string _nonce;
            private readonly MemoryStream _buffer = new MemoryStream();

            public CspNonceInjectingFilter(Stream baseStream, System.Web.HttpResponseBase response, string nonce)
            {
                _baseStream = baseStream;
                _response = response;
                _nonce = nonce;
            }

            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => _buffer.Length;

            public override long Position
            {
                get => _buffer.Position;
                set => throw new NotSupportedException();
            }

            public override void Flush()
            {
                if (_buffer.Length == 0)
                {
                    _baseStream.Flush();
                    return;
                }

                var html = Encoding.UTF8.GetString(_buffer.ToArray());
                var transformedHtml = AddNonce(html, _nonce);
                var outputBytes = Encoding.UTF8.GetBytes(transformedHtml);

                _response.Headers.Remove("Content-Security-Policy");
                _response.AddHeader("Content-Security-Policy", BuildCsp(_nonce));

                _baseStream.Write(outputBytes, 0, outputBytes.Length);
                _baseStream.Flush();
                _buffer.SetLength(0);
            }

            public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => _buffer.SetLength(value);
            public override void Write(byte[] buffer, int offset, int count) => _buffer.Write(buffer, offset, count);
        }
    }
}
