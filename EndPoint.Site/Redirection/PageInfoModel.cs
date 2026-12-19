using EndPoint.Site.Extensions;


namespace EndPoint.Site.Redirection;

public class PageInfoModel
{
    public PageInfoModel()
    {

    }

    public PageInfoModel(string url) : this(null, url)
    {

    }

    public PageInfoModel(string title, string url, string description = null)
    {
        Title = title;
        Url = url;
        Description = description;
    }

    public string Title { get; set; }
    public string Url { get; set; }
    public string Description { get; set; }


    public PageInfoModel Format(params object[] args)
    {
        return new PageInfoModel(Title, Url.Format(args));
    }

    public override string ToString()
    {
        return Url;
    }
}