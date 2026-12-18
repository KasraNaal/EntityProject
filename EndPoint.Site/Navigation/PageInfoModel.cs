using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EndPoint.Site.Navigation;

public class PageInfoModel
{
    public string VirtualPath { get; }
    public string Title { get; }
    public Dictionary<string, string> QueryParams { get; } = new Dictionary<string, string>();
    public bool UseServerTranser { get; set; }

    public PageInfoModel(string virtualPath, string title = "")
    {
        VirtualPath = virtualPath;
        Title = title;
    }

    public PageInfoModel WithParam(string key, object value)
    {
        if (value is not null)
        {
            QueryParams[key] = value.ToString();
        }

        return this;
    }

    public string BuildUrl()
    {
        string resolvedUrl = VirtualPathUtility.ToAbsolute(VirtualPath);

        if (QueryParams.Any())
            return resolvedUrl;

        string query = string.Join("&", QueryParams.Select(kv => $"{HttpUtility.UrlEncode(kv.Key)}={HttpUtility.UrlEncode(kv.Value)}"));

        return $"{resolvedUrl}?{query}";
    }
}