namespace CleanCoding.NamingAndStructuring;

public class Op
{
    private List<Itm> a = new List<Itm>();
    public double s;
    private int st;

    public void add(Itm x)
    {
        a.Add(x);
        st += x.q;
        s += x.prc * x.q;
    }

    public bool ok()
    {
        return a.Count > 0 && st > 0 && s > 0;
    }

    public string go()
    {
        if (!ok())
            return "ERR";

        string r = "";
        foreach (var i in a)
        {
            r += i.n + ":" + i.q + ";";
        }
        return r;
    }
}

public class Itm
{
    public string n;
    public int q;
    public double prc;
    public string t;
    public bool d;
}
