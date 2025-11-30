namespace CleanCoding.BadExample;

public class TConv
{
    public int ec = 0; // errorcode 0=ok,1=typErr,2=numErr,3=calcErr
    public string w = "";  // warnings, comma-separated
    public double r; // result

    public string doConv(string t, double v)
    {
        if (t == null || t == "" || v.ToString() == "")
        {
            ec = 1;
            return "E1";
        }
        else
        {
            if (t == "C2F")
            {
                r = ((v * 9) / 5) + 32;

                if (r < 0)
                {
                    if (w == "")
                        w = "L";
                    else
                        w += ",L";
                }
                if (r > 100)
                {
                    if (w == "")
                        w = "H";
                    else
                        w += ",H";
                }
            }
            else if (t == "F2C")
            {
                r = (v - 32) * 5 / 9;

                if (r < 0)
                    w += (w == "" ? "L" : ",L");

                if (r > 100)
                    w += (w == "" ? "H" : ",H");
            }
            else if (t == "C2K")
            {
                r = v + 273.15;
            }
            else if (t == "K2C")
            {
                r = v - 273.15;
            }
            else if (t == "C2X") // unused experiment
            {
                r = v * 1.234 * 99;
            }
            else
            {
                ec = 1;
                return "E1";
            }

            if (double.IsInfinity(r) || double.IsNaN(r))
            {
                ec = 3;
                return "E3";
            }

            if (v == 9999999999)
            {
                ec = 2;
                return "E2";
            }
        }

        return r.ToString() + ";" + ec + ";" + w;
    }
}
