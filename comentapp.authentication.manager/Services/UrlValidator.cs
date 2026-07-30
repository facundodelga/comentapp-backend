namespace Comentapp.AuthenticationManager.Endpoint.Services
{
    public static class UrlValidator
    {
        /// <summary>
        /// True si es una URL absoluta http(s). Null/empty se consideran válidos (borran el campo);
        /// usar <see cref="IsClear"/> para distinguir el caso de borrado.
        /// </summary>
        public static bool IsValidOrEmpty(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return true;
            }

            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>True si el valor pedido borra el campo (string vacío/blanco).</summary>
        public static bool IsClear(string? url) => string.IsNullOrWhiteSpace(url);
    }
}
